define(["OK/LoggerInfo","OK/LogRenderEventBuses","OK/EventBus","OK/EventFactoryForEventBus"],function(c,i,s,E){
var u = {};"use strict";function f(e,t){if(!(e instanceof t)){throw new TypeError("Cannot call a class as a function")}}function o(e,t){for(var a=0;a<t.length;a++){var n=t[a];n.enumerable=n.enumerable||false;n.configurable=true;if("value"in n)n.writable=true;Object.defineProperty(e,n.key,n)}}function v(e,t,a){if(t)o(e.prototype,t);return e}var l=function(){function e(){f(this,e)}v(e,[{key:"activate",value:function t(a){var n=a.getAttribute("data-render-log");if(n!=null){var r=JSON.parse(n);c.processAndSendSearchEventLogData(r);i.LOG_RENDER_EVENT.emit({element:a,eventData:r})}}},{key:"deactivate",value:function t(){}}]);return e}();u.LogRender=l
return u;
});
//# sourceMappingURL=LogRender_f1x4d4c2.js.map
