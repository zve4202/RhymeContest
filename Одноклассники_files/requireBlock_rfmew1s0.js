define(["OK/utils/utils","jquery","OK/logger","OK/AjaxNavigationLog","OK/utils/screens"],function(a,l,o,u,d){
var e = {};"use strict";function i(){a.ajax({url:this.getAttribute("data-url")}).done(a.updateBlockModelCallback)}function c(t){t.removeEventListener("click",i)}function n(t){t.addEventListener("click",i)}var r={activate:n,deactivate:c};e.activate=n;e.deactivate=c;e.default=r;Object.defineProperty(e,"__esModule",{value:true})
return e;
});
//# sourceMappingURL=requireBlock_rfmew1s0.js.map
