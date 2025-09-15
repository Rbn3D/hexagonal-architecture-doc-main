#!/bin/bash

# Vehicle Rental Microservice Test Runner
# This script runs all tests with proper dependency setup and provides comprehensive results

set -euo pipefail

# Colors for output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
WHITE='\033[1;37m'
NC='\033[0m' # No Color

# Default options
CLEANUP_AFTER=true
VERBOSE=false

# Parse command line arguments
while [[ $# -gt 0 ]]; do
    case $1 in
        --no-cleanup)
            CLEANUP_AFTER=false
            shift
            ;;
        --verbose|-v)
            VERBOSE=true
            shift
            ;;
        --help|-h)
            echo "Usage: $0 [OPTIONS]"
            echo ""
            echo "Options:"
            echo "  --no-cleanup      Don't stop MongoDB after tests"
            echo "  --verbose, -v     Show detailed test output"
            echo "  --help, -h        Show this help message"
            exit 0
            ;;
        *)
            echo "Unknown option: $1"
            echo "Use --help for usage information"
            exit 1
            ;;
    esac
done

function print_color() {
    local color=$1
    local text=$2
    echo -e "${color}${text}${NC}"
}

function print_header() {
    local title=$1
    echo ""
    print_color $BLUE "========================================"
    print_color $BLUE "$title"
    print_color $BLUE "========================================"
}

function check_docker_available() {
    if command -v docker >/dev/null 2>&1 && command -v docker-compose >/dev/null 2>&1; then
        return 0
    else
        return 1
    fi
}

function check_mongodb_running() {
    if docker ps --filter "name=vehicle-rental-mongo" --format "{{.Names}}" 2>/dev/null | grep -q "vehicle-rental-mongo"; then
        return 0
    else
        return 1
    fi
}

function start_test_mongodb() {
    print_color $YELLOW "Starting MongoDB for functional tests..."
    
    # Start MongoDB in detached mode
    if docker-compose up mongodb -d; then
        # Wait for MongoDB to be ready
        local max_attempts=30
        local attempt=0
        
        while [ $attempt -lt $max_attempts ]; do
            sleep 2
            ((attempt++))
            
            if docker exec vehicle-rental-mongo mongosh --eval "db.runCommand('ping').ok" --quiet >/dev/null 2>&1; then
                print_color $GREEN "✅ MongoDB is ready!"
                return 0
            fi
            
            if [ $((attempt % 5)) -eq 0 ]; then
                print_color $YELLOW "Waiting for MongoDB to be ready... (attempt $attempt/$max_attempts)"
            fi
        done
        
        print_color $RED "❌ MongoDB failed to start after $max_attempts attempts"
        return 1
    else
        print_color $RED "❌ Failed to start MongoDB"
        return 1
    fi
}

function stop_test_mongodb() {
    if [ "$CLEANUP_AFTER" = true ]; then
        print_color $YELLOW "Stopping test MongoDB..."
        if docker-compose stop mongodb >/dev/null 2>&1; then
            print_color $GREEN "✅ MongoDB stopped"
        else
            print_color $YELLOW "⚠️  Warning: Could not stop MongoDB"
        fi
    fi
}

function run_test_suite() {
    local test_project=$1
    local test_name=$2
    local description=$3
    
    print_header "Running $test_name"
    print_color $WHITE "$description"
    
    local logger_settings="console;verbosity=normal"
    
    print_color $BLUE "Executing: dotnet test \"$test_project\" --logger \"$logger_settings\""
    
    # Capture both stdout and stderr
    local test_output
    local exit_code
    
    if test_output=$(dotnet test "$test_project" --logger "$logger_settings" 2>&1); then
        exit_code=0
    else
        exit_code=$?
    fi
    
    if [ "$VERBOSE" = true ]; then
        print_color $BLUE "--- Test Output ---"
        echo "$test_output"
        print_color $BLUE "--- End Output ---"
    fi
    
    # Parse results from output
    local total_tests=0
    local passed_tests=0
    local failed_tests=0
    local skipped_tests=0
    
    # Parse the summary line format: "Con error: 0, Superado: 4, Omitido: 0, Total: 4"
    if echo "$test_output" | grep -q "Con error:.*Superado:.*Omitido:.*Total:"; then
        failed_tests=$(echo "$test_output" | sed -n 's/.*Con error: *\([0-9]\+\).*/\1/p')
        passed_tests=$(echo "$test_output" | sed -n 's/.*Superado: *\([0-9]\+\).*/\1/p')
        skipped_tests=$(echo "$test_output" | sed -n 's/.*Omitido: *\([0-9]\+\).*/\1/p')
        total_tests=$(echo "$test_output" | sed -n 's/.*Total: *\([0-9]\+\).*/\1/p')
    # English format fallback
    elif echo "$test_output" | grep -q "Failed:.*Passed:.*Skipped:.*Total:"; then
        failed_tests=$(echo "$test_output" | sed -n 's/.*Failed: *\([0-9]\+\).*/\1/p')
        passed_tests=$(echo "$test_output" | sed -n 's/.*Passed: *\([0-9]\+\).*/\1/p')
        skipped_tests=$(echo "$test_output" | sed -n 's/.*Skipped: *\([0-9]\+\).*/\1/p')
        total_tests=$(echo "$test_output" | sed -n 's/.*Total: *\([0-9]\+\).*/\1/p')
    # Try individual patterns
    elif echo "$test_output" | grep -q "Total:"; then
        total_tests=$(echo "$test_output" | sed -n 's/.*Total: *\([0-9]\+\).*/\1/p' | tail -1)
        passed_tests=$(echo "$test_output" | sed -n 's/.*Passed: *\([0-9]\+\).*/\1/p' | tail -1 || echo "0")
        failed_tests=$(echo "$test_output" | sed -n 's/.*Failed: *\([0-9]\+\).*/\1/p' | tail -1 || echo "0")
        skipped_tests=$(echo "$test_output" | sed -n 's/.*Skipped: *\([0-9]\+\).*/\1/p' | tail -1 || echo "0")
    elif echo "$test_output" | grep -q "Pruebas totales:"; then
        total_tests=$(echo "$test_output" | sed -n 's/.*Pruebas totales: *\([0-9]\+\).*/\1/p')
        passed_tests=$(echo "$test_output" | sed -n 's/.*Correcto: *\([0-9]\+\).*/\1/p' || echo "0")
        failed_tests=$(echo "$test_output" | sed -n 's/.*Incorrecto: *\([0-9]\+\).*/\1/p' || echo "0")
    fi
    
    # Default values if parsing failed
    total_tests=${total_tests:-0}
    passed_tests=${passed_tests:-0}
    failed_tests=${failed_tests:-0}
    skipped_tests=${skipped_tests:-0}
    
    # Extract individual test results from xUnit output
    local individual_tests=()
    
    # Extract passing tests: "Correctas TestClassName.TestMethodName"
    while IFS= read -r line; do
        if [[ $line =~ Correctas[[:space:]]+([^[:space:]]+) ]]; then
            local full_name="${BASH_REMATCH[1]}"
            # Extract method name (after last dot)
            local method_name="${full_name##*.}"
            individual_tests+=("PASS:$method_name")
        fi
    done <<< "$test_output"
    
    # Extract failing tests: "Con error TestClassName.TestMethodName"  
    while IFS= read -r line; do
        if [[ $line =~ Con\ error[[:space:]]+([^[:space:]]+) ]]; then
            local full_name="${BASH_REMATCH[1]}"
            # Extract method name (after last dot)
            local method_name="${full_name##*.}"
            individual_tests+=("FAIL:$method_name")
        fi
    done <<< "$test_output"
    
    # Show individual test results
    if [ ${#individual_tests[@]} -gt 0 ]; then
        print_color $WHITE "Individual Test Results:"
        for test_result in "${individual_tests[@]}"; do
            local result="${test_result%%:*}"
            local name="${test_result#*:}"
            case $result in
                "PASS")
                    print_color $GREEN "  [PASS] $name"
                    ;;
                "FAIL")
                    print_color $RED "  [FAIL] $name"
                    ;;
                "SKIP")
                    print_color $YELLOW "  [SKIP] $name"
                    ;;
            esac
        done
    elif [ $total_tests -gt 0 ]; then
        # Fallback to summary if no individual tests found
        print_color $WHITE "Individual Test Results:"
        if [ $passed_tests -gt 0 ]; then
            print_color $GREEN "  [PASS] $passed_tests test(s) passed"
        fi
        if [ $failed_tests -gt 0 ]; then
            print_color $RED "  [FAIL] $failed_tests test(s) failed"
        fi
        if [ $skipped_tests -gt 0 ]; then
            print_color $YELLOW "  [SKIP] $skipped_tests test(s) skipped"
        fi
    fi
    
    if [ $exit_code -eq 0 ] && [ $failed_tests -eq 0 ]; then
        print_color $GREEN "SUCCESS: $test_name - $passed_tests/$total_tests PASSED"
        echo "$test_name|$total_tests|$passed_tests|$failed_tests|$skipped_tests|0" >> /tmp/test_results.tmp
    else
        print_color $RED "FAILED: $test_name - $passed_tests/$total_tests passed, $failed_tests failed"
        
        # Show failure summary
        if echo "$test_output" | grep -q -E "FAIL|Con error|Mensaje de error"; then
            print_color $RED "Failure Summary:"
            echo "$test_output" | grep -E "FAIL|Con error|Mensaje de error" | head -5 | while IFS= read -r line; do
                print_color $RED "  $line"
            done
        fi
        
        echo "$test_name|$total_tests|$passed_tests|$failed_tests|$skipped_tests|$exit_code" >> /tmp/test_results.tmp
    fi
}

# Main execution
print_header "Vehicle Rental Microservice - Test Runner"
print_color $WHITE "This script will run all tests with proper dependency setup"

# Check if Docker is available
if ! check_docker_available; then
    print_color $RED "ERROR: Docker is not available. Infrastructure and Functional tests will fail."
    print_color $YELLOW "   Please install Docker to run all tests."
    exit 1
fi

# Check current directory
if [ ! -f "src/microservice.sln" ] && [ ! -d "src" ]; then
    print_color $RED "ERROR: Please run this script from the project root directory"
    print_color $RED "       Expected to find src/microservice.sln"
    exit 1
fi

# Initialize test results file
rm -f /tmp/test_results.tmp

# Build solution first
print_header "Building Solution"
print_color $WHITE "Building all projects to ensure compilation succeeds..."

if build_output=$(dotnet build src/microservice.sln --configuration Release --verbosity minimal 2>&1); then
    print_color $GREEN "SUCCESS: Build successful"
else
    print_color $RED "ERROR: Build failed - tests cannot run"
    if [ "$VERBOSE" = true ]; then
        echo "$build_output"
    fi
    exit $?
fi

# Record start time
start_time=$(date +%s)

# 1. Run Unit Tests (no dependencies)
run_test_suite \
    "test/unit/GtMotive.Estimate.Microservice.UnitTests/" \
    "Unit Tests" \
    "Testing business logic in isolation using mocks"

# 2. Run Infrastructure and Functional Tests (both require MongoDB via Docker)
mongo_started=false

if ! check_mongodb_running; then
    if start_test_mongodb; then
        mongo_started=true
    fi
else
    print_color $GREEN "SUCCESS: MongoDB is already running"
    mongo_started=true
fi

if [ "$mongo_started" = true ]; then
    # Wait a bit more for MongoDB to be fully ready
    sleep 3
    
    # Run Infrastructure Tests (require MongoDB despite KeyVault config issues)
    run_test_suite \
        "test/infrastructure/GtMotive.Estimate.Microservice.InfrastructureTests/" \
        "Infrastructure Tests" \
        "Testing HTTP endpoints with WebApplicationFactory (requires MongoDB)"
    
    # Run Functional Tests
    run_test_suite \
        "test/functional/GtMotive.Estimate.Microservice.FunctionalTests/" \
        "Functional Tests" \
        "End-to-end tests with real MongoDB database"
    
    stop_test_mongodb
else
    print_color $RED "ERROR: Failed to start MongoDB - Infrastructure and Functional Tests will fail"
    echo "Infrastructure Tests|5|0|5|0|-1" >> /tmp/test_results.tmp
    echo "Functional Tests|2|0|2|0|-1" >> /tmp/test_results.tmp
fi

# Summary Report
end_time=$(date +%s)
duration=$((end_time - start_time))
duration_formatted=$(printf "%02d:%02d" $((duration / 60)) $((duration % 60)))

print_header "TEST EXECUTION SUMMARY"
print_color $BLUE "Execution Time: $duration_formatted"
echo ""

total_tests=0
total_passed=0
total_failed=0
total_skipped=0

if [ -f /tmp/test_results.tmp ]; then
    while IFS='|' read -r test_name total passed failed skipped exit_code; do
        total_tests=$((total_tests + total))
        total_passed=$((total_passed + passed))
        total_failed=$((total_failed + failed))
        total_skipped=$((total_skipped + skipped))
        
        if [ $failed -eq 0 ] && [ $exit_code -eq 0 ]; then
            status="✅ PASS"
            color=$GREEN
        elif [ $skipped -eq $total ]; then
            status="⏭️  SKIP"
            color=$YELLOW
        else
            status="❌ FAIL"
            color=$RED
        fi
        
        printf "├─ %-18s %s (%d/%d)\n" "$test_name" "$status" "$passed" "$total" | print_color $color "$(cat)"
    done < /tmp/test_results.tmp
fi

echo ""
print_color $BLUE "OVERALL RESULTS:"
print_color $WHITE "├─ Total Tests:   $total_tests"
print_color $GREEN "├─ Passed:        $total_passed"
if [ $total_failed -eq 0 ]; then
    print_color $GREEN "├─ Failed:        $total_failed"
else
    print_color $RED "├─ Failed:        $total_failed"
fi
print_color $YELLOW "└─ Skipped:       $total_skipped"

# Exit code based on results
if [ $total_failed -eq 0 ]; then
    echo ""
    print_color $GREEN "🎉 Test execution completed successfully!"
    rm -f /tmp/test_results.tmp
    exit 0
else
    echo ""
    print_color $YELLOW "⚠️  Some tests failed. Check the detailed output above."
    print_color $BLUE "   See TESTING.md for troubleshooting information."
    rm -f /tmp/test_results.tmp
    exit 1
fi