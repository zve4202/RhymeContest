define(["OK/NewsFetchCoordinator","OK/utils/storage","OK/utils/environment","OK/cookie","OK/logger"],function(u,b,d,g,h){
var c = {};"use strict";var n={};function s(){u.default.addBlock("PS")}function r(e,i){if(!n[e]){n[e]=[]}n[e].push(i);return function(){var t=n[e];if(t){var o=t.indexOf(i);if(o>=0){t.splice(o,1)}if(t.length===0){delete n[e]}}}}function f(e){var i=OK.util.parseJsonCorrected(e);if(i){Object.keys(i).forEach(function(t){var o=n[t];if(o){var l=i[t];o.forEach(function(v){v(l)})}})}}var a={activate:s,subscribe:r,setNewContent:f};c.activate=s;c.default=a;c.setNewContent=f;c.subscribe=r;Object.defineProperty(c,"__esModule",{value:true})
return c;
});
//# sourceMappingURL=Pushes_gdeq5g1n.js.map
