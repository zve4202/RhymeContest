define([],function(){
var r = {};"use strict";/*!
 * jQuery throttle / debounce - v1.1 - 3/7/2010
 * http://benalman.com/projects/jquery-throttle-debounce-plugin/
 *
 * Copyright (c) 2010 "Cowboy" Ben Alman
 * Dual licensed under the MIT and GPL licenses.
 * http://benalman.com/about/license/
 */function p(i,f,u,e){var t,s=0;if(typeof f!=="boolean"){e=u;u=f;f=void 0}return function h(){var o=this,a=Date.now()-s,d=arguments;function n(){s=Date.now();u.apply(o,d)}function c(){t=void 0}if(e&&!t){n()}if(t){clearTimeout(t)}if(e===void 0&&a>i){n()}else if(f!==true){t=setTimeout(e?c:n,e===void 0?i-a:i)}}}r.default=p;Object.defineProperty(r,"__esModule",{value:true})
return r;
});
//# sourceMappingURL=throttle_n5abvd2o.js.map
