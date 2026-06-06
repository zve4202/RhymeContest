define([],function(){
var r = {};"use strict";function i(t,d,a){var c=document.getElementsByTagName("link");for(var n=0,s=c.length;n<s;n++){if(c[n].getAttribute("href")===t){if(a){a(c[n])}return}}var e=document.createElement("link");e.rel="stylesheet";e.type="text/css";e.href=t;if(a){e.addEventListener("load",function(){a(t)});e.addEventListener("error",function(v){a.error(v)})}var l=document.head||document.getElementsByTagName("head")[0];l.appendChild(e)}function u(t){var d=t.getAttribute("data-url");if(d){i(d)}}var f={load:i,activate:u};r.activate=u;r.default=f;r.load=i;Object.defineProperty(r,"__esModule",{value:true})
return r;
});
//# sourceMappingURL=css-loader_brt9s9j7.js.map
