define([],function(){
var l = {};"use strict";var n=new Map;var p="javascript-resolver-module";var E=function(r){var t=document.createElement("script");t.setAttribute("type","text/javascript");t.setAttribute("async","true");t.setAttribute("src",r);t.setAttribute(p,"true");return t};var f=function(r){var t=arguments.length>1&&arguments[1]!==void 0?arguments[1]:{};var o=t.maxAttemptsCount,A=o===void 0?1:o;if(n.has(r)){return n.get(r)}var a=function(s){return new Promise(function(d,u){var e=E(r);var c=function(){e.removeEventListener("load",v);e.removeEventListener("error",m)};var v=function(){c();d()};var m=function(){c();document.head.removeChild(e);if(s<A){a(s+1).then(d).catch(u)}else{u(new Error("Error while loading ".concat(e.src)))}};e.addEventListener("load",v);e.addEventListener("error",m);document.head.appendChild(e)})};var i=a(1);n.set(r,i);return i};l.load=f
return l;
});
//# sourceMappingURL=JavascriptModuleResolver_bsoxuobt.js.map
