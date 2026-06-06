define([],function(){
var i = {};"use strict";function l(e,n){if(!(e instanceof n)){throw new TypeError("Cannot call a class as a function")}}function r(e,n){for(var t=0;t<n.length;t++){var a=n[t];a.enumerable=a.enumerable||false;a.configurable=true;if("value"in a)a.writable=true;Object.defineProperty(e,a.key,a)}}function u(e,n,t){if(n)r(e.prototype,n);return e}var f=function(){function e(){l(this,e);this.start=performance.now()}u(e,[{key:"elapsedMillis",value:function n(){return performance.now()-this.start}}]);return e}();i.DurationJs=f
return i;
});
//# sourceMappingURL=DurationJs_cygf3x0e.js.map
