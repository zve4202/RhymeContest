define(["OK/metrics/MyTrackerService","OK/metrics/utils","OK/metrics/TimespentTrackerTypes","OK/metrics/Service","OK/StatLogger","OK/logger"],function(e,s,T,p,m,v){
var r = {};"use strict";var c={trackTimespent:function n(t){e.myTrackerService.trackCustomEvent(t,false);s.logDataInternally(e.myTrackerService.logPrefix,e.myTrackerService.serviceName,t.type,String(t.activity))},startTimespent:function n(t,i){var a={id:i,type:e.EventType.START_TIMESPENT,activity:t,canUseInBackground:false};this.trackTimespent(a)},stopTimespent:function n(t,i){var a={id:i,type:e.EventType.STOP_TIMESPENT,activity:t};this.trackTimespent(a)},startPlayerTimespent:function n(t){var i={id:t,type:e.EventType.START_PLAYER_TIMESPENT,activity:T.ActivityId.PLAYER};this.trackTimespent(i)}};r.TimespentTrackerService=c
return r;
});
//# sourceMappingURL=TimespentTrackerService_bojitqyc.js.map
