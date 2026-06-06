define(["OK/utils/throttle"],function(v){
var e = {};"use strict";var i=[];var c=[];var s=[];var l=false;var a=null;var S=100;var d=false;var u;if(WeakMap){u=new WeakMap}function o(){if(!d){d=true;window.addEventListener("scroll",g)}}var p=v.default(S,function(r){for(var n=0,t=i.length;n<t;n++){i[n](r)}a=setTimeout(h.bind(null,r),S)});function g(r){var n=r;clearTimeout(a);if(!l){L(n)}p(n)}function L(r){l=true;for(var n=0,t=c.length;n<t;n++){c[n](r)}}function h(r){l=false;for(var n=0,t=s.length;n<t;n++){s[n](r)}}function m(r,n){var t=n.indexOf(r);if(t!==-1){n.splice(t,1)}}function f(r,n,t){t.push(n);if(u){u.set(n,r)}return m.bind(null,n,t)}function w(){o();return l}function T(r,n){o();return f(r,n,i)}function b(r,n){o();return f(r,n,c)}function k(r,n){o();return f(r,n,s)}e.isScrolling=w;e.onScroll=T;e.onScrollStarted=b;e.onScrollStopped=k
return e;
});
//# sourceMappingURL=windowScrolling_dau9rwxk.js.map
