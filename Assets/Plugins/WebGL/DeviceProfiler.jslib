// File: Assets/Plugins/WebGL/DeviceProfiler.jslib

mergeInto(LibraryManager.library, {

// This function will be called from C#
RequestHardwareProfile: function() {
// Call the internal profiling function
const hardwareProfileJson = GetHardwareProfileInternal();

// Send the resulting JSON string back to a specific GameObject in Unity
// Note: 'unityInstance' is the modern way to reference the game instance.
// For older Unity versions, you might use 'SendMessage'.
if (unityInstance) {
unityInstance.SendMessage('DeviceProfiler', 'ReceiveHardwareProfile', hardwareProfileJson);
} else {
// Fallback for older Unity templates
SendMessage('DeviceProfiler', 'ReceiveHardwareProfile', hardwareProfileJson);
}
}
});

// This internal function contains the logic from Section 2.
// It is not merged into the library directly but is used by the exported function.
function GetHardwareProfileInternal() {
const profile = {
gpu: "Unknown",
cpuCores: 0,
ram: 0
};

try {
const canvas = document.createElement('canvas');
const gl = canvas.getContext('webgl', { powerPreference: "high-performance" }) ||
canvas.getContext('experimental-webgl', { powerPreference: "high-performance" });

if (gl) {
const debugInfo = gl.getExtension('WEBGL_debug_renderer_info');
if (debugInfo) {
profile.gpu = UTF8ToString(gl.getParameter(debugInfo.UNMASKED_RENDERER_WEBGL));
} else {
profile.gpu = UTF8ToString(gl.getParameter(gl.RENDERER));
}
} else {
profile.gpu = "WebGL context not available";
}
} catch (e) {
profile.gpu = "Error retrieving GPU info";
}

if (navigator.hardwareConcurrency) {
profile.cpuCores = navigator.hardwareConcurrency;
}

if (navigator.deviceMemory) {
profile.ram = navigator.deviceMemory;
}

// Note the use of stringToUTF8 and _malloc for returning strings to C# if not using SendMessage
// But since we use SendMessage, we can just work with standard JS strings.
return JSON.stringify(profile);
}