define([],function(){
var l = {};"use strict";function s(r,n){if(!(r instanceof n)){throw new TypeError("Cannot call a class as a function")}}function i(r,n){for(var a=0;a<n.length;a++){var e=n[a];e.enumerable=e.enumerable||false;e.configurable=true;if("value"in e)e.writable=true;Object.defineProperty(r,e.key,e)}}function c(r,n,a){if(n)i(r.prototype,n);return r}var f=function(){function r(n){s(this,r);this.resources=n}c(r,[{key:"loadImage",value:function n(a,e){var o=a.wrappers[e];var t=new Image,u=this.resources.icons;return new Promise(function(d,m){t.onload=function(){o.setImg(t);d(a)};t.onerror=m;t.src=u[o.icon]})}},{key:"load",value:function n(a){var e=[];for(var o=0,t=a.length;o<t;o++){var u=a[o];e.push(this.loadImage(u,"simpleMode"),this.loadImage(u,"superMode"))}return Promise.all(e).then(function(){return a})}}]);return r}();l.default=f;Object.defineProperty(l,"__esModule",{value:true})
return l;
});
//# sourceMappingURL=ReactionResourcesLoader_m4yldgcm.js.map
