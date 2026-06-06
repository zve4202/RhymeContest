define(["OK/EventBus","OK/EventFactoryForEventBus"],function(r,s){
var o = {};"use strict";var a=r.EventBus.factory("nativeHooks");var e=a("loaded");function i(){var n;if((n=OK==null?void 0:OK.hooks)==null?void 0:n.ready){return Promise.resolve()}return new Promise(function(v){function t(){v();e.off(t)}e.on(t,null)})}o.EVENT_LOADED=e;o.nativeHooksLoaded=i
return o;
});
//# sourceMappingURL=nativeHooksUtils_e764zx6a.js.map
