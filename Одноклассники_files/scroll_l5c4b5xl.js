define([],function(){
var i = {};"use strict";function e(a,r){var n=v(r);var t=f;var o=Date.now();var u=a.scrollTop;var l=u;this._animationId=o;var s=(function(){if(this._animationId!==o){return}var m=Math.min(Date.now()-o,n);var c=Math.round(t(m,u,r,n));a.scrollTop+=c-l;l=c;if(m<n){requestAnimationFrame(s)}}).bind(this);requestAnimationFrame(s)}function f(a,r,n,t){if((a/=t/2)<1)return n/2*a*a+r;return-n/2*(--a*(a-2)-1)+r}function v(a){var r=Math.min(500,Math.max(300,Math.abs(a)*3));return Math.floor(r)}var d={animateVScroll:e};i.animateVScroll=e;i.default=d;Object.defineProperty(i,"__esModule",{value:true})
return i;
});
//# sourceMappingURL=scroll_l5c4b5xl.js.map
