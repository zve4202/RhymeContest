define(["OK/GwtExperimentsCfg","OK/logger","OK/GwtConfig","OK/StatLogger"],function(n,s,f,l){
var g = {};"use strict";var r=function(){var e=n.GwtExperimentsCfg.getInstance();if(!e){return}var t=Object.getOwnPropertyNames(window.require.s.contexts._.defined);var i=e.getModulesLoggingPattern();var u=t.reduce(function(o,a){if(i==null?void 0:i.test(a)){o.push({operation:"modules",params:[a]})}return o},[]);s.batch(u,{send:true});window.removeEventListener("beforeunload",r)};var d=function(){var e;var t=(e=n.GwtExperimentsCfg.getInstance())==null?void 0:e.isModulesLoggingEnabled();if(t){window.addEventListener("beforeunload",r)}};g.activate=d
return g;
});
//# sourceMappingURL=loggingModules_e89w6yjt.js.map
