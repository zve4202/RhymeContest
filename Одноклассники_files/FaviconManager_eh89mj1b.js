define([],function(){
var n = {};"use strict";var r=3;var o;var t=new Promise(function(e){o=e});function c(e){o(e)}function a(e){return t.then(function(i){i.registerFavicon(e===0?r:e)})}function v(e){return t.then(function(i){i.removeFavicon(e===0?r:e)})}var u={init:c,registerFavicon:a,removeFavicon:v};n.default=u;n.init=c;n.registerFavicon=a;n.removeFavicon=v;Object.defineProperty(n,"__esModule",{value:true})
return n;
});
//# sourceMappingURL=FaviconManager_eh89mj1b.js.map
