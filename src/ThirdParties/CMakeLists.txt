# ThirdParty libraries configuration
project(ThirdParty)

# Build configuration
option(BUILD_SHARED_LIBS "Build using shared libraries" OFF)

# find_package (Vulkan REQUIRED)


# Platform-specific configurations
if(APPLE)
    message(STATUS "Configuring ThirdParty for macOS")
    # Objective-C is already enabled in main CMakeLists.txt
    
    # macOS-specific SDL audio configuration
    set(SDL_AUDIO_DRIVER "coreaudio")
    
elseif(UNIX AND NOT APPLE)
    message(STATUS "Configuring ThirdParty for Linux")
    
    # Linux-specific SDL audio configuration
    # Prefer ALSA over PulseAudio for better compatibility
    set(SDL_AUDIO_DRIVER "alsa")
    
    # Find required system libraries for Linux
    find_package(PkgConfig REQUIRED)
    
    # Check for ALSA
    pkg_check_modules(ALSA alsa)
    if(NOT ALSA_FOUND)
        message(WARNING "ALSA not found. Audio may not work properly.")
    endif()
    
elseif(WIN32)
    message(STATUS "Configuring ThirdParty for Windows")
    # Windows-specific configurations can be added here
    set(SDL_AUDIO_DRIVER "directsound")
endif()

#set(CMAKE_INSTALL_PREFIX "${CMAKE_BINARY_DIR}/Engine/ThirdParty")

# Configure harfbuzz
set(HB_BUILD_TESTS OFF CACHE BOOL "Build harfbuzz tests")
set(HB_BUILD_UTILS OFF CACHE BOOL "Build harfbuzz utilities")
set(HB_HAVE_FREETYPE ON CACHE BOOL "Enable FreeType support in harfbuzz")
# set(ASSIMP_WARNINGS_AS_ERRORS OFF CACHE BOOL "Disable warnings as errors in Assimp")
# set(ASSIMP_BUILD_ZLIB ON CACHE BOOL "Enable compiling with zlib support")

# Modern rendering dependencies - no SDL_image or SDL_ttf needed
# We use stb_image for textures and FreeType directly for fonts

# Cross-platform CMake compatibility fixes
if(CMAKE_VERSION VERSION_GREATER_EQUAL "3.27")
    # Fix CMake compatibility issue with FreeType for newer CMake versions
    set(CMAKE_POLICY_VERSION_MINIMUM 3.5 CACHE STRING "Minimum CMake policy version for compatibility")
endif()

# Configure stb libraries (header-only)
message(STATUS "Adding stb libraries for image loading...")

# Configure FreeType for direct font rendering
find_package(Freetype QUIET)
if(FREETYPE_FOUND)
    message(STATUS "Using system FreeType: ${FREETYPE_VERSION_STRING}")
else()
    message(STATUS "FreeType not found, will use bundled version if available")
endif()

add_subdirectory(SDL)
add_subdirectory(SDL_mixer)
add_subdirectory(Vulkan-Headers)
# add_subdirectory(glm)
# add_subdirectory(fmt)
# add_subdirectory(tinyobjloader)
# add_subdirectory(freetype)
# add_subdirectory(assimp)

# # Create stb header-only library
# add_library(stb INTERFACE)
# target_include_directories(stb INTERFACE ${CMAKE_CURRENT_SOURCE_DIR}/stb)

# # Create imgui library
# add_library(imgui STATIC
#     imgui/imgui.cpp
#     imgui/imgui_draw.cpp
#     imgui/imgui_widgets.cpp
#     imgui/imgui_tables.cpp
#     imgui/backends/imgui_impl_sdl3.cpp
#     imgui/backends/imgui_impl_vulkan.cpp
# )
# target_include_directories(imgui PUBLIC ${CMAKE_CURRENT_SOURCE_DIR}/imgui)

# # Add nlohmann/json as a submodule
# add_library(nlohmann_json INTERFACE)
# target_include_directories(nlohmann_json INTERFACE ${CMAKE_CURRENT_SOURCE_DIR}/nlohmann/include)

# Link nlohmann_json to ThirdParty
add_library(ThirdParty INTERFACE)
target_link_libraries(
    ThirdParty INTERFACE 
    SDL3::SDL3 
    SDL3_mixer::SDL3_mixer
    Vulkan::Headers
)

# Add FreeType if available
if(FREETYPE_FOUND)
    target_link_libraries(ThirdParty INTERFACE ${FREETYPE_LIBRARIES})
    target_include_directories(ThirdParty INTERFACE ${FREETYPE_INCLUDE_DIRS})
endif()