define(["OK/logger"],function(c){
var r = {};"use strict";function u(e){if(e&&e.__esModule)return e;var t=Object.create(null);if(e){Object.keys(e).forEach(function(n){if(n!=="default"){var a=Object.getOwnPropertyDescriptor(e,n);Object.defineProperty(t,n,a.get?a:{enumerable:true,get:function(){return e[n]}})}})}t.default=e;return t}var o=u(c);function i(e){var t=arguments.length>1&&arguments[1]!==void 0?arguments[1]:null;o.success("reaction-log",e,t)}function g(e){var t=arguments.length>1&&arguments[1]!==void 0?arguments[1]:null;o.success("reaction-log",e,t)}r.logReaction=i;r.logReactionError=g
return r;
});
//# sourceMappingURL=ReactionLogger_odwopmwl.js.map
