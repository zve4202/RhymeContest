define(["OK/NewsFetchCoordinator","OK/ToolbarBubble","OK/LayoutEventBuses","OK/utils/storage","OK/utils/environment","OK/cookie","OK/logger","OK/EventBus","OK/EventFactoryForEventBus"],function(n,s,l,f,E,B,C,b,g){
var e = {};"use strict";var o="counter_ToolbarDiscussions";var r="DPC";function u(){n.default.addBlock(r)}function i(d){try{var v=d.match(/<!--\s*(\{.*?\})\s*-->/);if(v){var t=JSON.parse(v[1]);if(t&&typeof t.counter==="number"){var a=s.wrap(o);if(a&&a.getCount()<t.counter){a.update(t.counter);l.UPDATE_COUNTER.emit({id:o,newValue:t.counter})}}}}catch(N){}}function c(){n.default.removeBlock(r)}var _={activate:u,setNewContent:i,deactivate:c};e.activate=u;e.deactivate=c;e.default=_;e.setNewContent=i;Object.defineProperty(e,"__esModule",{value:true})
return e;
});
//# sourceMappingURL=DiscussionsPushController_od3o8spc.js.map
