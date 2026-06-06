define(["OK/EventBus","OK/EventFactoryForEventBus"],function(n,T){
var E = {};"use strict";var t="comment.events";var e=n.EventBus.factory(t);var v=e("created");var r=e("restored");var M=e("edited");E.COMMENT_CREATED=v;E.COMMENT_EDITED=M;E.COMMENT_RESTORED=r;E.CommentEventBuses=t
return E;
});
//# sourceMappingURL=CommentEventBuses_d1uxw58a.js.map
