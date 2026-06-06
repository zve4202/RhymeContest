define(["OK/HookModel","OK/utils/utils","jquery","OK/logger","OK/AjaxNavigationLog","OK/utils/screens"],function(t,l,g,f,h,m){
var e = {};"use strict";var a;function n(i){var o=i.getAttribute("data-loader-id"),r=t.extractHookId(o);a=t.hookActivated(r);a.then(s);function s(){setTimeout(function(){var c=document.createEvent("MouseEvents"),u=i.parentNode.getElementsByClassName("js-show-more")[0];c.initEvent("click",false,true);u.dispatchEvent(c)})}}function d(i){var o=i.getAttribute("data-loader-id"),r=t.extractHookId(o);if(a){t.removeObserver(a,r)}}var v={activate:n,deactivate:d};e.activate=n;e.deactivate=d;e.default=v;Object.defineProperty(e,"__esModule",{value:true})
return e;
});
//# sourceMappingURL=FeedExperiments_e2hm0a3a.js.map
