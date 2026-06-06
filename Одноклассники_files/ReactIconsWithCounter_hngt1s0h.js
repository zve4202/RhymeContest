define(["OK/LinkedHooksStore"],function(i){
var c = {};"use strict";function f(e,t){if(!(e instanceof t)){throw new TypeError("Cannot call a class as a function")}}function l(e,t){for(var a=0;a<t.length;a++){var n=t[a];n.enumerable=n.enumerable||false;n.configurable=true;if("value"in n)n.writable=true;Object.defineProperty(e,n.key,n)}}function o(e,t,a){if(t)l(e.prototype,t);return e}var u=i.collections.ICON_REACTIONS;var r=function(){function e(){f(this,e)}o(e,[{key:"activate",value:function t(a){this.el=a;this.hookId=a.getAttribute("data-req");this.refId=a.getAttribute("data-likeref");i.add(this.refId,u,this.hookId)}},{key:"deactivate",value:function t(){i.remove(this.refId,u,this.hookId)}}]);return e}();c.default=r;Object.defineProperty(c,"__esModule",{value:true})
return c;
});
//# sourceMappingURL=ReactIconsWithCounter_hngt1s0h.js.map
