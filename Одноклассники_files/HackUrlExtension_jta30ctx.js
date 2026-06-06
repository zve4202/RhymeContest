define([],function(){
var l = {};"use strict";function i(n,e){if(!(n instanceof e)){throw new TypeError("Cannot call a class as a function")}}function r(n,e){for(var t=0;t<e.length;t++){var a=e[t];a.enumerable=a.enumerable||false;a.configurable=true;if("value"in a)a.writable=true;Object.defineProperty(n,a.key,a)}}function u(n,e,t){if(e)r(n.prototype,e);return n}var f=function(){function n(){i(this,n)}u(n,[{key:"getName",value:function e(){return"HackUrlExtension"}},{key:"isLayerUrl",value:function e(){return false}},{key:"isSkipHandleOnHistoryChanged",value:function e(){return false}},{key:"handleOnHistoryChanged",value:function e(){return false}},{key:"handleOnNavigate",value:function e(){return false}}]);return n}();l.HackUrlExtension=f
return l;
});
//# sourceMappingURL=HackUrlExtension_jta30ctx.js.map
