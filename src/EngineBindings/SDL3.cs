using System.Runtime.InteropServices;

namespace VulkanSdlEngine;

public static partial class SDL3
{
    private const string LibName = "SDL3";

#if !DYNAMIC_LOAD_OFF
    static SDL3()
    {
        try { NativeLibrary.SetDllImportResolver(typeof(SDL3).Assembly, Resolver); } catch { }
    }

    private static IntPtr Resolver(string libraryName, System.Reflection.Assembly assembly, DllImportSearchPath? searchPath)
    {
        if (libraryName == LibName)
        {
            if (NativeLibrary.TryLoad(Path.Combine(AppContext.BaseDirectory, "libSDL3.so"), out IntPtr handle)) return handle;
        }
        return IntPtr.Zero;
    }
#endif

    [Flags]
    public enum SDL_InitFlags : uint
    {
        Video = 0x00000020u,
        Events = 0x00004000u,
    }

    [Flags]
    public enum SDL_WindowFlags : ulong
    {
        Vulkan = 0x0000000000001000u,
        Hidden = 0x0000000000000008u,
    }

    public enum SDL_LogCategory
    {
        Application = 0,
        Error,
        Assert,
        System,
        Audio,
        Video,
        Render,
        Input,
        Test,
        Reserved1,
        Reserved2,
        Reserved3,
        Custom
    }

    public enum SDL_LogPriority
    {
        Invalid = 0,
        Trace,
        Debug,
        Verbose,
        Info,
        Warn,
        Error,
        Critical,
        Count
    }

    public enum SDL_EventType : uint
    {
        Quit = 0x100,
    }

    [StructLayout(LayoutKind.Explicit, Size = 128)]
    public struct SDL_Event
    {
        [FieldOffset(0)]
        public uint type;
    }

    [LibraryImport(LibName, EntryPoint = "SDL_GetError")]
    public static partial IntPtr GetError();

    public static string? GetErrorString() => Marshal.PtrToStringUTF8(GetError());

    [LibraryImport(LibName, EntryPoint = "SDL_Init")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool Init(SDL_InitFlags flags);

    [LibraryImport(LibName, EntryPoint = "SDL_PollEvent")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool PollEvent(out SDL_Event @event);

    [LibraryImport(LibName, EntryPoint = "SDL_CreateWindowWithProperties")]
    public static partial IntPtr CreateWindowWithProperties(IntPtr props);

    [LibraryImport(LibName, EntryPoint = "SDL_CreateProperties")]
    public static partial IntPtr CreateProperties();

    [LibraryImport(LibName, EntryPoint = "SDL_SetStringProperty")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetStringProperty(IntPtr props, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, [MarshalAs(UnmanagedType.LPUTF8Str)] string value);

    [LibraryImport(LibName, EntryPoint = "SDL_SetNumberProperty")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetNumberProperty(IntPtr props, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, long value);

    [LibraryImport(LibName, EntryPoint = "SDL_SetBooleanProperty")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool SetBooleanProperty(IntPtr props, [MarshalAs(UnmanagedType.LPUTF8Str)] string name, [MarshalAs(UnmanagedType.Bool)] bool value);

    [LibraryImport(LibName, EntryPoint = "SDL_DestroyProperties")]
    public static partial void DestroyProperties(IntPtr props);

    [LibraryImport(LibName, EntryPoint = "SDL_CreateWindow")]
    public static partial IntPtr CreateWindow([MarshalAs(UnmanagedType.LPUTF8Str)] string title, int w, int h, SDL_WindowFlags flags);

    [LibraryImport(LibName, EntryPoint = "SDL_DestroyWindow")]
    public static partial void DestroyWindow(IntPtr window);

    [LibraryImport(LibName, EntryPoint = "SDL_Quit")]
    public static partial void Quit();

    [LibraryImport(LibName, EntryPoint = "SDL_Vulkan_CreateSurface")]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool Vulkan_CreateSurface(IntPtr window, IntPtr instance, IntPtr allocator, out ulong surface);

    [LibraryImport(LibName, EntryPoint = "SDL_Vulkan_GetInstanceExtensions")]
    public static partial IntPtr Vulkan_GetInstanceExtensions(out uint count);
}
