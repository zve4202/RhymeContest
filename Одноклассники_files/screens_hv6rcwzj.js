define([],function(){
var t = {};"use strict";function a(n){var e,r;if("true"===document.body.getAttribute("data-uic")){if(OK.getCurrentDesktopModelId){e=OK.getCurrentDesktopModelId();if(OK.Layers&&OK.Layers.isAnyLayerOpened()){r=e;e=OK.Layers.getTopLayerId()}if(e){n.setRequestHeader("OK-Screen",e)}if(r){n.setRequestHeader("OK-PrevScreen",r)}}}}var d={apply:a};t.apply=a;t.default=d;Object.defineProperty(t,"__esModule",{value:true})
return t;
});
//# sourceMappingURL=screens_hv6rcwzj.js.map
