define([],function(){
var o = {};"use strict";function m(i,r,t){if(!document.head&&!document.body){throw new Error("DOM must be loaded")}r([i],t,function(n){if(t.error){t.error(n)}})}function a(i){var r=arguments.length>1&&arguments[1]!==void 0?arguments[1]:{};var t=r.maxAttemptsCount||1;var n=r.attemptNumber||0;var s=n<=t;return new Promise(function(d,f){return window.require(i,d,function(c){var u=c.requireModules;if(u){u.forEach(function(e){window.require.undef(e)})}if(!u||!s){return f(c)}return a(u,Object.assign({},r,{attemptNumber:n+1})).then(function(e){return d(e)}).catch(function(e){return f(e)})})})}o.load=m;o.loadWithRetry=a
return o;
});
//# sourceMappingURL=RequireJSModuleResolver_ekle3d99.js.map
