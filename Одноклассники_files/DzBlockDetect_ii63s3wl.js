define(["OK/cookie"],function(r){
var e = {};"use strict";var t=null;var n=function(){if(t){return t}t=fetch("//dzen.ru/partner/ok").then(function(){return false}).catch(function(){return true});return t};var c=function(){n().then(function(i){r.setCookie("__dzbd",String(i),15,"/")})};var u={activate:c};e.activate=c;e.default=u;e.detectDzenBlock=n;Object.defineProperty(e,"__esModule",{value:true})
return e;
});
//# sourceMappingURL=DzBlockDetect_ii63s3wl.js.map
