using System.Runtime.InteropServices;

namespace VulkanSdlEngine;

public static partial class Vulkan
{
    private const string LibName = "vulkan"; // Adjust for Linux (libvulkan.so) or Windows (vulkan-1.dll)

#if !DYNAMIC_LOAD_OFF
    static Vulkan()
    {
        try { NativeLibrary.SetDllImportResolver(typeof(Vulkan).Assembly, Resolver); } catch { }
    }

    private static IntPtr Resolver(string libraryName, System.Reflection.Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName == LibName)
        {
            if (NativeLibrary.TryLoad(Path.Combine(AppContext.BaseDirectory, "libvulkan.so"), out IntPtr handle)) return handle;
        }
        return IntPtr.Zero;
    }
#endif

    public enum VkResult
    {
        Success = 0,
        NotReady = 1,
        Timeout = 2,
        EventSet = 3,
        EventReset = 4,
        Incomplete = 5,
        ErrorOutOfHostMemory = -1,
        ErrorOutOfDeviceMemory = -2,
        ErrorInitializationFailed = -3,
        ErrorDeviceLost = -4,
        ErrorExtensionNotPresent = -7,
        ErrorFeatureNotPresent = -8,
        ErrorIncompatibleDriver = -9,
    }

    public enum VkStructureType
    {
        ApplicationInfo = 0,
        InstanceCreateInfo = 1,
        DeviceQueueCreateInfo = 2,
        DeviceCreateInfo = 3,
        SubmitInfo = 4,
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VkApplicationInfo
    {
        public VkStructureType sType;
        public IntPtr pNext;
        public IntPtr pApplicationName;
        public uint applicationVersion;
        public IntPtr pEngineName;
        public uint engineVersion;
        public uint apiVersion;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VkInstanceCreateInfo
    {
        public VkStructureType sType;
        public IntPtr pNext;
        public uint flags;
        public IntPtr pApplicationInfo;
        public uint enabledLayerCount;
        public IntPtr ppEnabledLayerNames;
        public uint enabledExtensionCount;
        public IntPtr ppEnabledExtensionNames;
    }

    [LibraryImport(LibName, EntryPoint = "vkCreateInstance")]
    public static partial VkResult CreateInstance(in VkInstanceCreateInfo pCreateInfo, IntPtr pAllocator, out IntPtr pInstance);

    [LibraryImport(LibName, EntryPoint = "vkDestroyInstance")]
    public static partial void DestroyInstance(IntPtr instance, IntPtr pAllocator);

    [LibraryImport(LibName, EntryPoint = "vkDestroySurfaceKHR")]
    public static partial void DestroySurfaceKHR(IntPtr instance, ulong surface, IntPtr pAllocator);

    [LibraryImport(LibName, EntryPoint = "vkEnumeratePhysicalDevices")]
    public static partial VkResult EnumeratePhysicalDevices(IntPtr instance, ref uint pPhysicalDeviceCount, IntPtr pPhysicalDevices);

    [StructLayout(LayoutKind.Sequential)]
    public struct VkExtent3D
    {
        public uint width;
        public uint height;
        public uint depth;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VkQueueFamilyProperties
    {
        public uint queueFlags;
        public uint queueCount;
        public uint timestampValidBits;
        public VkExtent3D minImageTransferGranularity;
    }

    [LibraryImport(LibName, EntryPoint = "vkGetPhysicalDeviceQueueFamilyProperties")]
    public static partial void GetPhysicalDeviceQueueFamilyProperties(IntPtr physicalDevice, ref uint pQueueFamilyPropertyCount, IntPtr pQueueFamilyProperties);

    [StructLayout(LayoutKind.Sequential)]
    public struct VkDeviceQueueCreateInfo
    {
        public VkStructureType sType;
        public IntPtr pNext;
        public uint flags;
        public uint queueFamilyIndex;
        public uint queueCount;
        public IntPtr pQueuePriorities;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct VkDeviceCreateInfo
    {
        public VkStructureType sType;
        public IntPtr pNext;
        public uint flags;
        public uint queueCreateInfoCount;
        public IntPtr pQueueCreateInfos;
        public uint enabledLayerCount;
        public IntPtr ppEnabledLayerNames;
        public uint enabledExtensionCount;
        public IntPtr ppEnabledExtensionNames;
        public IntPtr pEnabledFeatures;
    }

    [LibraryImport(LibName, EntryPoint = "vkCreateDevice")]
    public static partial VkResult CreateDevice(IntPtr physicalDevice, in VkDeviceCreateInfo pCreateInfo, IntPtr pAllocator, out IntPtr pDevice);

    [LibraryImport(LibName, EntryPoint = "vkDestroyDevice")]
    public static partial void DestroyDevice(IntPtr device, IntPtr pAllocator);

    public static uint MakeVersion(uint major, uint minor, uint patch)
    {
        return (major << 22) | (minor << 12) | patch;
    }
}
