cmake_minimum_required(VERSION 3.10.0)
project(NitroGenEngine VERSION 0.1.0 LANGUAGES C CXX)

set(CMAKE_CXX_STANDARD 23)
set(CMAKE_C_COMPILER /usr/bin/clang CACHE FILEPATH "Path to C compiler")
set(CMAKE_CXX_COMPILER /usr/bin/clang++ CACHE FILEPATH "Path to C++ compiler")
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

# Threading configuration
set(CMAKE_THREAD_PREFER_PTHREAD TRUE)
set(THREADS_PREFER_PTHREAD_FLAG TRUE)

# Platform-specific configurations
if(APPLE)
    message(STATUS "Configuring for macOS")
    # Let CMake find the best compiler on macOS
    # Enable Objective-C for macOS specific features
    enable_language(OBJC)
    
elseif(UNIX AND NOT APPLE)
    message(STATUS "Configuring for Linux")
    # Let CMake find the best compiler on Linux
    # Linux-specific definitions
    add_definitions(-DLINUX=1)
    
elseif(WIN32)
    message(STATUS "Configuring for Windows")
    # Windows-specific configurations
    if (POLICY CMP0141)
        cmake_policy(SET CMP0141 NEW)
        set(CMAKE_MSVC_DEBUG_INFORMATION_FORMAT "$<IF:$<AND:$<C_COMPILER_ID:MSVC>,$<CXX_COMPILER_ID:MSVC>>,$<$<CONFIG:Debug,RelWithDebInfo>:EditAndContinue>,$<$<CONFIG:Debug,RelWithDebInfo>:ProgramDatabase>>")
    endif()
endif()

if(NOT CMAKE_BUILD_TYPE)
    set(CMAKE_BUILD_TYPE Debug CACHE STRING "Choose the type of build" FORCE)
endif()


include(CTest)
enable_testing()

message(STATUS "Build type: ${CMAKE_BUILD_TYPE}")
message(STATUS "C Compiler: ${CMAKE_C_COMPILER}")
message(STATUS "CXX Compiler: ${CMAKE_CXX_COMPILER}")
message(STATUS "CXX Standard: ${CMAKE_CXX_STANDARD}")

if(EXISTS "${CMAKE_SOURCE_DIR}/Content")
    add_subdirectory(Content)
endif()

add_subdirectory(src/ThirdParties)