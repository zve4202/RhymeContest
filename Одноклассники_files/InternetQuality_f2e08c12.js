define([],function(){
var t = {};"use strict";var o=function(r){r["GOOD"]="good";r["NORMAL"]="normal";r["BAD"]="bad";return r}(o||{});var s=1e3;var u=10;var f=location.protocol+"//"+location.hostname;var a=0;var c=function(){var r=performance.getEntriesByType("resource").filter(function(e){return e.transferSize>s&&Math.floor(e.responseEnd)-Math.floor(e.responseStart)>u&&e.name.startsWith(f)}).slice(-5).sort(function(e,d){return e.transferSize-d.transferSize}).pop();if(!r){return a}var n=(r.responseEnd-r.responseStart)/1e3;var v=r.transferSize*8e-6;var i=Number((v/n).toFixed(2));performance.clearResourceTimings();a=i;return i};var l=function(){var r;var n=((r=navigator==null?void 0:navigator.connection)==null?void 0:r.downlink)||c();if(n>5){return"good"}if(n>.35){return"normal"}return"bad"};t.InternetQuality=o;t.getInternetQuality=l
return t;
});
//# sourceMappingURL=InternetQuality_f2e08c12.js.map
