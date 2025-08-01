/* Bracket v1.0.0 - 2025-07-24
 * Copyright (c) 2025 MOTB
*/

// Window scroll listener
window.registerWindowScrollListener = function (dotNetHelper) {
	window.addEventListener('scroll', function () {
		dotNetHelper.invokeMethodAsync('OnWindowScroll', {
			scrollTop: window.scrollY || document.documentElement.scrollTop,
			scrollLeft: window.scrollX || document.documentElement.scrollLeft
		});

		/* TODO Remove log */
        console.log("Window scrolled to:", window.scrollY || document.documentElement.scrollTop);
	});
};