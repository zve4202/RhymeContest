define([],function(){
var r = {};"use strict";function u(n,t){if(!(n instanceof t)){throw new TypeError("Cannot call a class as a function")}}function f(n,t){for(var a=0;a<t.length;a++){var e=t[a];e.enumerable=e.enumerable||false;e.configurable=true;if("value"in e)e.writable=true;Object.defineProperty(n,e.key,e)}}function l(n,t,a){if(t)f(n.prototype,t);return n}var s=function(){function n(t){u(this,n);this.data=t}l(n,[{key:"getTimeout",value:function t(a){var e="timeout.".concat(a);var i=this.data.hasOwnProperty(e)?this.data[e]:null;return i!==null?i:this.data["timeout.default"]}},{key:"getTransition",value:function t(a){var e="transition.".concat(a);var i=this.data.hasOwnProperty(e)?this.data[e]:null;return i!==null?!!i:!!this.data["transition.default"]}}]);return n}();r.BannerRefreshPolicyCfgJs=s
return r;
});
//# sourceMappingURL=_RefreshPolicyCfgJs_b20mns8t.js.map
