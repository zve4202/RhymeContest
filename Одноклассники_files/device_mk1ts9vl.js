define([],function(){
var o = {};"use strict";var n={isDev:typeof WP_IS_DEV==="boolean"?WP_IS_DEV:false,isServerRendering:typeof WP_SR==="boolean"?WP_SR:typeof navigator==="undefined"};function i(){var e;if(n.isServerRendering){return!!((e=graalGlobalProxyObject==null?void 0:graalGlobalProxyObject.customAdditionalData)==null?void 0:e.isTouchDevice)}return"ontouchstart"in window||navigator.maxTouchPoints>0||navigator.msMaxTouchPoints>0}function r(){var e;if(n.isServerRendering){return!!((e=graalGlobalProxyObject==null?void 0:graalGlobalProxyObject.customAdditionalData)==null?void 0:e.isSupportsHover)}if(typeof window.matchMedia!=="function"){return true}return window.matchMedia("(hover: hover)").matches&&window.matchMedia("(pointer: fine)").matches}function t(e){return i()||!r()}o.isTouchScreen=t;o.supportsHover=r
return o;
});
//# sourceMappingURL=device_mk1ts9vl.js.map
