using System.Runtime.InteropServices;
using VulkanSdlEngine;

Console.WriteLine("Initializing Graphics Engine...");

// 1. Initialize SDL3
if (!SDL3.Init(SDL3.SDL_InitFlags.Video | SDL3.SDL_InitFlags.Events))
{
    Console.WriteLine("Failed to initialize SDL3.");
    return;
}

// 2. Create SDL Window with Vulkan flag use properties for SDL3
IntPtr props = SDL3.CreateProperties();
SDL3.SetStringProperty(props, "title", "Vulkan Engine");
SDL3.SetNumberProperty(props, "width", 800);
SDL3.SetNumberProperty(props, "height", 600);
SDL3.SetBooleanProperty(props, "vulkan", true);

IntPtr window = SDL3.CreateWindowWithProperties(props);
SDL3.DestroyProperties(props);

if (window == IntPtr.Zero)
{
    Console.WriteLine($"Failed to create SDL window. error: {SDL3.GetErrorString()}");
    SDL3.Quit();
    return;
}

// 3. Setup Vulkan
unsafe
{
    // Get extensions needed for SDL surface
    IntPtr extensionsPtr = SDL3.Vulkan_GetInstanceExtensions(out uint extensionCount);
    string[] extensions = new string[extensionCount];
    for (int i = 0; i < extensionCount; i++)
    {
        IntPtr extPtr = Marshal.ReadIntPtr(extensionsPtr, i * IntPtr.Size);
        extensions[i] = Marshal.PtrToStringAnsi(extPtr)!;
    }

    Console.WriteLine($"Vulkan Extensions required: {string.Join(", ", extensions)}");

    // Create Application Info
    Vulkan.VkApplicationInfo appInfo = new()
    {
        sType = Vulkan.VkStructureType.ApplicationInfo,
        pApplicationName = Marshal.StringToHGlobalAnsi("MyVulkanApp"),
        applicationVersion = Vulkan.MakeVersion(1, 0, 0),
        pEngineName = Marshal.StringToHGlobalAnsi("NoEngine"),
        engineVersion = Vulkan.MakeVersion(1, 0, 0),
        apiVersion = Vulkan.MakeVersion(1, 3, 0)
    };

    // Convert extensions to native pointers
    IntPtr[] extensionNamesPtrs = new IntPtr[extensionCount];
    for (int i = 0; i < extensionCount; i++)
    {
        extensionNamesPtrs[i] = Marshal.StringToHGlobalAnsi(extensions[i]);
    }

    fixed (IntPtr* pExtensionNames = extensionNamesPtrs)
    {
        Vulkan.VkInstanceCreateInfo createInfo = new()
        {
            sType = Vulkan.VkStructureType.InstanceCreateInfo,
            pApplicationInfo = (IntPtr)(&appInfo),
            enabledExtensionCount = extensionCount,
            ppEnabledExtensionNames = (IntPtr)pExtensionNames
        };

        Vulkan.VkResult result = Vulkan.CreateInstance(in createInfo, IntPtr.Zero, out IntPtr instance);
        if (result == Vulkan.VkResult.Success)
        {
            Console.WriteLine("Vulkan Instance created successfully!");

            // Create Surface
            if (!SDL3.Vulkan_CreateSurface(window, instance, IntPtr.Zero, out ulong surface))
            {
                Console.WriteLine("Failed to create Vulkan surface.");
                Vulkan.DestroyInstance(instance, IntPtr.Zero);
                return;
            }
            Console.WriteLine("Vulkan Surface created successfully!");

            // Pick Physical Device
            uint deviceCount = 0;
            Vulkan.EnumeratePhysicalDevices(instance, ref deviceCount, IntPtr.Zero);
            if (deviceCount == 0)
            {
                Console.WriteLine("No Vulkan physical devices found.");
                Vulkan.DestroyInstance(instance, IntPtr.Zero);
                return;
            }

            IntPtr[] physicalDevices = new IntPtr[deviceCount];
            fixed (IntPtr* pDevices = physicalDevices)
            {
                Vulkan.EnumeratePhysicalDevices(instance, ref deviceCount, (IntPtr)pDevices);
            }
            
            IntPtr physicalDevice = physicalDevices[0]; // Just pick the first one for simplicity
            Console.WriteLine($"Found {deviceCount} physical devices. Using the first one.");

            // Get Queue Families
            uint queueFamilyCount = 0;
            Vulkan.GetPhysicalDeviceQueueFamilyProperties(physicalDevice, ref queueFamilyCount, IntPtr.Zero);
            Vulkan.VkQueueFamilyProperties[] queueFamilies = new Vulkan.VkQueueFamilyProperties[queueFamilyCount];
            fixed (Vulkan.VkQueueFamilyProperties* pQueueFamilies = queueFamilies)
            {
                Vulkan.GetPhysicalDeviceQueueFamilyProperties(physicalDevice, ref queueFamilyCount, (IntPtr)pQueueFamilies);
            }

            uint? graphicsQueueFamilyIndex = null;
            for (uint i = 0; i < queueFamilyCount; i++)
            {
                if ((queueFamilies[i].queueFlags & 0x1) != 0) // VK_QUEUE_GRAPHICS_BIT
                {
                    graphicsQueueFamilyIndex = i;
                    break;
                }
            }

            if (!graphicsQueueFamilyIndex.HasValue)
            {
                Console.WriteLine("Could not find a graphics queue family.");
                Vulkan.DestroyInstance(instance, IntPtr.Zero);
                return;
            }

            // Create Logical Device
            float queuePriority = 1.0f;
            Vulkan.VkDeviceQueueCreateInfo queueCreateInfo = new()
            {
                sType = Vulkan.VkStructureType.DeviceQueueCreateInfo,
                queueFamilyIndex = graphicsQueueFamilyIndex.Value,
                queueCount = 1,
                pQueuePriorities = (IntPtr)(&queuePriority)
            };

            Vulkan.VkDeviceCreateInfo deviceCreateInfo = new()
            {
                sType = Vulkan.VkStructureType.DeviceCreateInfo,
                queueCreateInfoCount = 1,
                pQueueCreateInfos = (IntPtr)(&queueCreateInfo)
            };

            result = Vulkan.CreateDevice(physicalDevice, in deviceCreateInfo, IntPtr.Zero, out IntPtr device);
            if (result == Vulkan.VkResult.Success)
            {
                Console.WriteLine("Vulkan Logical Device created successfully!");

                // Main Loop
                bool running = true;
                while (running)
                {
                    while (SDL3.PollEvent(out SDL3.SDL_Event ev))
                    {
                        if (ev.type == (uint)SDL3.SDL_EventType.Quit)
                        {
                            running = false;
                        }
                    }
                    // TODO: Rendering
                }

                Vulkan.DestroyDevice(device, IntPtr.Zero);
            }
            else
            {
                Console.WriteLine($"Failed to create logical device: {result}");
            }

            // Cleanup Instance and Surface
            Vulkan.DestroySurfaceKHR(instance, surface, IntPtr.Zero);
            Vulkan.DestroyInstance(instance, IntPtr.Zero);
        }
        else
        {
            Console.WriteLine($"Failed to create Vulkan instance: {result}");
        }
    }

    // Free allocated strings
    Marshal.FreeHGlobal(appInfo.pApplicationName);
    Marshal.FreeHGlobal(appInfo.pEngineName);
    foreach (var ptr in extensionNamesPtrs) Marshal.FreeHGlobal(ptr);
}

Console.WriteLine("Press any key to exit...");
Console.ReadKey();

SDL3.DestroyWindow(window);
SDL3.Quit();
