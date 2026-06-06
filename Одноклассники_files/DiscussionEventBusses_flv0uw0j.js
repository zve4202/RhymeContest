define(["OK/EventBus","OK/EventFactoryForEventBus"],function(e,o){
var s = {};"use strict";var n="discussion.bus";var r=e.EventBus.factory(n);var i=r("sortingChange");var t=r("sortingApplied");var E=r("sortingLoadError");s.DiscussionBussesPrefix=n;s.LOAD_ERROR=E;s.SORTING_APPLIED=t;s.SORTING_CHANGE=i
return s;
});
//# sourceMappingURL=DiscussionEventBusses_flv0uw0j.js.map
