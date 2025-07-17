export function getWindowDimensions () {
    console.log("getWindowDimensions called");
    // This function returns the current window dimensions
    console.log("Window dimensions:", window.innerWidth, window.innerHeight);
    return {
        width: window.innerWidth,
        height: window.innerHeight
    };
};
