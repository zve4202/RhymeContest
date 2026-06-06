define(["OK/utils/vanilla","OK/AjaxNavigationLog","OK/logger","OK/utils/screens"],function(a,v,d,l){
var e = {};"use strict";function i(){if(document.visibilityState!=="visible"){return}var t=window.OK.getCurrentStateLink()+"&cmd=Avatar";t=t.replace("&st.layer.cmd=PopLayerClose","");a.ajax({url:t}).then(function(o){a.updateBlockModelCallback(o)})}function n(){document.addEventListener("visibilitychange",i)}function c(){document.removeEventListener("visibilitychange",i)}var r={activate:n,deactivate:c};e.activate=n;e.deactivate=c;e.default=r;Object.defineProperty(e,"__esModule",{value:true})
return e;
});
//# sourceMappingURL=mainAvatarUpdater_jktkp1ig.js.map
