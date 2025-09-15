# Vehicle Rental Microservice Test Runner
# This script runs all tests with proper dependency setup and provides comprehensive results

param(
    [switch]$CleanupAfter = $true,
    [switch]$Verbose = $false
)

# Colors for output
$Red = [System.ConsoleColor]::Red
$Green = [System.ConsoleColor]::Green
$Yellow = [System.ConsoleColor]::Yellow
$Blue = [System.ConsoleColor]::Blue
$White = [System.ConsoleColor]::White

function Write-ColorText {
    param([string]$Text, [System.ConsoleColor]$Color = $White)
    Write-Host $Text -ForegroundColor $Color
}

function Write-Header {
    param([string]$Title)
    Write-Host ""
    Write-ColorText "========================================" $Blue
    Write-ColorText $Title $Blue
    Write-ColorText "========================================" $Blue
}

function Test-DockerAvailable {
    try {
        docker --version | Out-Null
        docker-compose --version | Out-Null
        return $true
    }
    catch {
        return $false
    }
}

function Test-MongoDBRunning {
    try {
        $result = docker ps --filter "name=vehicle-rental-mongo" --format "{{.Names}}" 2>$null
        return $result -contains "vehicle-rental-mongo"
    }
    catch {
        return $false
    }
}

function Start-TestMongoDB {
    Write-ColorText "Starting MongoDB for functional tests..." $Yellow
    
    try {
        # Start MongoDB in detached mode
        docker-compose up mongodb -d
        
        # Wait for MongoDB to be ready
        $maxAttempts = 30
        $attempt = 0
        
        do {
            Start-Sleep -Seconds 2
            $attempt++
            $isReady = docker exec vehicle-rental-mongo mongosh --eval "db.runCommand('ping').ok" --quiet 2>$null
            
            if ($attempt % 5 -eq 0) {
                Write-ColorText "Waiting for MongoDB to be ready... (attempt $attempt/$maxAttempts)" $Yellow
            }
        } while (-not $isReady -and $attempt -lt $maxAttempts)
        
        if ($isReady) {
            Write-ColorText "SUCCESS: MongoDB is ready!" $Green
            return $true
        }
        else {
            Write-ColorText "ERROR: MongoDB failed to start after $maxAttempts attempts" $Red
            return $false
        }
    }
    catch {
        Write-ColorText "ERROR: Failed to start MongoDB: $($_.Exception.Message)" $Red
        return $false
    }
}

function Stop-TestMongoDB {
    if ($CleanupAfter) {
        Write-ColorText "Stopping test MongoDB..." $Yellow
        try {
            docker-compose stop mongodb
            Write-ColorText "SUCCESS: MongoDB stopped" $Green
        }
        catch {
            Write-ColorText "WARNING: Could not stop MongoDB: $($_.Exception.Message)" $Yellow
        }
    }
}

function Run-TestSuite {
    param(
        [string]$TestProject,
        [string]$TestName,
        [string]$Description,
        [string[]]$Prerequisites = @()
    )
    
    Write-Header "Running $TestName"
    Write-ColorText $Description $White
    
    # Check prerequisites
    foreach ($prereq in $Prerequisites) {
        Write-ColorText "Checking prerequisite: $prereq" $Yellow
    }
    
    # Use normal verbosity but with console and trx loggers to get better results
    $loggerSettings = "console;verbosity=normal"
    
    try {
        Write-ColorText "Executing: dotnet test `"$TestProject`" --logger `"$loggerSettings`"" $Blue
        
        $testOutput = dotnet test "$TestProject" --logger $loggerSettings 2>&1
        $exitCode = $LASTEXITCODE
        
        if ($Verbose) {
            Write-ColorText "--- Test Output ---" $Blue
            $testOutput | ForEach-Object { Write-Host $_ }
            Write-ColorText "--- End Output ---" $Blue
        }
        
        # Parse results from output
        $totalTests = 0
        $passedTests = 0
        $failedTests = 0
        $skippedTests = 0
        $testResults = @()
        
        # Try multiple parsing patterns
        $outputText = $testOutput -join "`n"
        
        # Parse the summary line format: "Con error: 0, Superado: 4, Omitido: 0, Total: 4"  
        if ($outputText -match "Con error:\s*(\d+),\s*Superado:\s*(\d+),\s*Omitido:\s*(\d+),\s*Total:\s*(\d+)") {
            $failedTests = [int]$matches[1]
            $passedTests = [int]$matches[2]
            $skippedTests = [int]$matches[3]
            $totalTests = [int]$matches[4]
        }
        # English patterns fallback
        elseif ($outputText -match "Failed:\s*(\d+),\s*Passed:\s*(\d+),\s*Skipped:\s*(\d+),\s*Total:\s*(\d+)") {
            $failedTests = [int]$matches[1]
            $passedTests = [int]$matches[2]
            $skippedTests = [int]$matches[3]
            $totalTests = [int]$matches[4]
        }
        # Alternative parsing
        else {
            # Individual patterns
            if ($outputText -match "Total:\s*(\d+)") { $totalTests = [int]$matches[1] }
            if ($outputText -match "Passed:\s*(\d+)") { $passedTests = [int]$matches[1] }  
            if ($outputText -match "Failed:\s*(\d+)") { $failedTests = [int]$matches[1] }
            if ($outputText -match "Skipped:\s*(\d+)") { $skippedTests = [int]$matches[1] }
            
            # Spanish patterns - handle both multiline and single patterns
            if ($outputText -match "Pruebas totales:\s*(\d+)") { 
                $totalTests = [int]$matches[1]
            }
            if ($outputText -match "Correcto:\s*(\d+)") { 
                $passedTests = [int]$matches[1] 
            }
            if ($outputText -match "Incorrecto:\s*(\d+)") { 
                $failedTests = [int]$matches[1] 
            }
            # If no failures mentioned, assume 0 failed
            if ($totalTests -gt 0 -and $passedTests -gt 0 -and $failedTests -eq 0 -and $outputText -notmatch "Incorrecto") {
                $failedTests = 0
            }
            
            # If we have pass/fail counts but no total, calculate it
            if ($totalTests -eq 0 -and ($passedTests -gt 0 -or $failedTests -gt 0)) {
                $totalTests = $passedTests + $failedTests + $skippedTests
            }
        }
        
        # Extract individual test results from xUnit output
        # Pattern for xUnit test results: "Correctas TestClassName.TestMethodName [timing]"
        $xunitPassPattern = "Correctas\s+([^\[\r\n]+)"
        $xunitFailPattern = "Con error\s+([^\[\r\n]+)"
        
        $passMatches = [regex]::Matches($outputText, $xunitPassPattern)
        foreach ($match in $passMatches) {
            $fullTestName = $match.Groups[1].Value.Trim()
            # Extract just the method name (last part after last dot)
            if ($fullTestName -match "\.([^\.]+)$") {
                $methodName = $Matches[1]
            } else {
                $methodName = $fullTestName
            }
            $testResults += @{
                Result = "PASS"
                Name = $methodName
                FullName = $fullTestName
            }
        }
        
        $failMatches = [regex]::Matches($outputText, $xunitFailPattern)
        foreach ($match in $failMatches) {
            $fullTestName = $match.Groups[1].Value.Trim()
            # Extract just the method name (last part after last dot)
            if ($fullTestName -match "\.([^\.]+)$") {
                $methodName = $Matches[1]
            } else {
                $methodName = $fullTestName
            }
            $testResults += @{
                Result = "FAIL"
                Name = $methodName
                FullName = $fullTestName
            }
        }
        
        # If no individual test results found but we have totals, create summary
        if ($testResults.Count -eq 0 -and $totalTests -gt 0) {
            if ($passedTests -gt 0) {
                $testResults += @{ Result = "PASS"; Name = "$passedTests test(s) passed"; FullName = "Summary" }
            }
            if ($failedTests -gt 0) {
                $testResults += @{ Result = "FAIL"; Name = "$failedTests test(s) failed"; FullName = "Summary" }
            }
            if ($skippedTests -gt 0) {
                $testResults += @{ Result = "SKIP"; Name = "$skippedTests test(s) skipped"; FullName = "Summary" }
            }
        }
        
        $result = @{
            TestName = $TestName
            Total = $totalTests
            Passed = $passedTests
            Failed = $failedTests
            Skipped = $skippedTests
            ExitCode = $exitCode
            Output = $testOutput
            IndividualResults = $testResults
        }
        
        # Show individual test results
        if ($testResults.Count -gt 0) {
            Write-ColorText "Individual Test Results:" $White
            foreach ($testResult in $testResults) {
                $emoji = switch ($testResult.Result) {
                    "PASS" { "[PASS]" }
                    "FAIL" { "[FAIL]" }
                    "SKIP" { "[SKIP]" }
                    default { "[INFO]" }
                }
                $color = switch ($testResult.Result) {
                    "PASS" { $Green }
                    "FAIL" { $Red }
                    "SKIP" { $Yellow }
                    default { $White }
                }
                Write-ColorText "  $emoji $($testResult.Name)" $color
            }
        }
        
        if ($exitCode -eq 0 -and $failedTests -eq 0) {
            Write-ColorText "SUCCESS: $TestName - $passedTests/$totalTests PASSED" $Green
        }
        else {
            Write-ColorText "FAILED: $TestName - $passedTests/$totalTests passed, $failedTests failed" $Red
            
            # Show failure summary
            $failureLines = $testOutput | Where-Object { $_ -match "FAIL|Con error|Mensaje de error|Assert\." }
            if ($failureLines) {
                Write-ColorText "Failure Details:" $Red
                $failureLines | Select-Object -First 3 | ForEach-Object { 
                    Write-ColorText "  $_" $Red 
                }
            }
        }
        
        return $result
    }
    catch {
        Write-ColorText "ERROR: Exception running $TestName : $($_.Exception.Message)" $Red
        return @{
            TestName = $TestName
            Total = 0
            Passed = 0
            Failed = 1
            Skipped = 0
            ExitCode = -1
            Output = $_.Exception.Message
            IndividualResults = @()
        }
    }
}

# Main execution
Write-Header "Vehicle Rental Microservice - Test Runner"
Write-ColorText "This script will run all tests with proper dependency setup" $White

# Check if Docker is available
$dockerAvailable = Test-DockerAvailable

if (-not $dockerAvailable) {
    Write-ColorText "ERROR: Docker is not available. Infrastructure and Functional tests will fail." $Red
    Write-ColorText "   Please install Docker to run all tests." $Yellow
    exit 1
}

# Check current directory
if (-not (Test-Path "src/microservice.sln") -and -not (Test-Path "src")) {
    Write-ColorText "ERROR: Please run this script from the project root directory" $Red
    Write-ColorText "       Expected to find src/microservice.sln" $Red
    exit 1
}

# Build solution first
Write-Header "Building Solution"
Write-ColorText "Building all projects to ensure compilation succeeds..." $White

try {
    $buildOutput = dotnet build src/microservice.sln --configuration Release --verbosity minimal 2>&1
    $buildExitCode = $LASTEXITCODE
    
    if ($buildExitCode -eq 0) {
        Write-ColorText "SUCCESS: Build successful" $Green
    }
    else {
        Write-ColorText "ERROR: Build failed - tests cannot run" $Red
        if ($Verbose) {
            $buildOutput | ForEach-Object { Write-Host $_ }
        }
        exit $buildExitCode
    }
}
catch {
    Write-ColorText "ERROR: Build exception: $($_.Exception.Message)" $Red
    exit 1
}

# Initialize test results
$allResults = @()
$startTime = Get-Date

# 1. Run Unit Tests (no dependencies)
$unitTestResult = Run-TestSuite `
    -TestProject "test/unit/GtMotive.Estimate.Microservice.UnitTests/" `
    -TestName "Unit Tests" `
    -Description "Testing business logic in isolation using mocks"

$allResults += $unitTestResult

# 2. Run Infrastructure and Functional Tests (both require MongoDB via Docker)
$mongoStarted = $false

if (-not (Test-MongoDBRunning)) {
    $mongoStarted = Start-TestMongoDB
}
else {
    Write-ColorText "SUCCESS: MongoDB is already running" $Green
    $mongoStarted = $true
}

if ($mongoStarted) {
    # Wait a bit more for MongoDB to be fully ready
    Start-Sleep -Seconds 3
    
    # Run Infrastructure Tests (require MongoDB despite KeyVault config issues)
    $infraTestResult = Run-TestSuite `
        -TestProject "test/infrastructure/GtMotive.Estimate.Microservice.InfrastructureTests/" `
        -TestName "Infrastructure Tests" `
        -Description "Testing HTTP endpoints with WebApplicationFactory (requires MongoDB)" `
        -Prerequisites @("MongoDB running on localhost:27017")
    
    $allResults += $infraTestResult
    
    # Run Functional Tests
    $functionalTestResult = Run-TestSuite `
        -TestProject "test/functional/GtMotive.Estimate.Microservice.FunctionalTests/" `
        -TestName "Functional Tests" `
        -Description "End-to-end tests with real MongoDB database" `
        -Prerequisites @("MongoDB running on localhost:27017")
    
    $allResults += $functionalTestResult
    
    Stop-TestMongoDB
}
else {
    Write-ColorText "ERROR: Failed to start MongoDB - Infrastructure and Functional Tests will fail" $Red
    $allResults += @{
        TestName = "Infrastructure Tests"
        Total = 5
        Passed = 0
        Failed = 5
        Skipped = 0
        ExitCode = -1
        Output = "MongoDB dependency not available"
    }
    $allResults += @{
        TestName = "Functional Tests"
        Total = 2
        Passed = 0
        Failed = 2
        Skipped = 0
        ExitCode = -1
        Output = "MongoDB dependency not available"
    }
}

# Summary Report
$endTime = Get-Date
$duration = $endTime - $startTime

Write-Header "TEST EXECUTION SUMMARY"
Write-ColorText "Execution Time: $($duration.ToString('mm\:ss'))" $Blue
Write-ColorText "" $White

$totalTests = 0
$totalPassed = 0
$totalFailed = 0
$totalSkipped = 0

foreach ($result in $allResults) {
    $totalTests += $result.Total
    $totalPassed += $result.Passed
    $totalFailed += $result.Failed
    $totalSkipped += $result.Skipped
    
    $status = if ($result.Failed -eq 0 -and $result.ExitCode -eq 0) { "PASS" } 
              elseif ($result.Skipped -eq $result.Total) { "SKIP" }
              else { "FAIL" }
    
    $color = if ($result.Failed -eq 0 -and $result.ExitCode -eq 0) { $Green }
             elseif ($result.Skipped -eq $result.Total) { $Yellow }
             else { $Red }
    
    Write-ColorText ("|- {0,-18} {1} ({2}/{3})" -f $result.TestName, $status, $result.Passed, $result.Total) $color
}

Write-ColorText "" $White
Write-ColorText "OVERALL RESULTS:" $Blue
Write-ColorText "|- Total Tests:   $totalTests" $White
Write-ColorText "|- Passed:        $totalPassed" $Green
Write-ColorText "|- Failed:        $totalFailed" $(if ($totalFailed -eq 0) { $Green } else { $Red })
Write-ColorText "|- Skipped:       $totalSkipped" $Yellow

# Exit code based on results
$overallSuccess = $totalFailed -eq 0

if ($overallSuccess) {
    Write-ColorText "" $White
    Write-ColorText "SUCCESS: Test execution completed successfully!" $Green
    exit 0
}
else {
    Write-ColorText "" $White
    Write-ColorText "WARNING: Some tests failed. Check the detailed output above." $Yellow
    Write-ColorText "   See TESTING.md for troubleshooting information." $Blue
    exit 1
}