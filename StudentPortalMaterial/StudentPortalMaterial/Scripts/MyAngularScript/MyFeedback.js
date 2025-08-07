app.filter('unique', function () {
    return function (items, filterOn) {
        if (filterOn === false) {
            return items;
        }
        if ((filterOn || angular.isUndefined(filterOn)) && angular.isArray(items)) {
            var hashCheck = {}, newItems = [];

            var extractValueToCompare = function (item) {
                if (angular.isObject(item) && angular.isString(filterOn)) {
                    return item[filterOn];
                } else {
                    return item;
                }
            };

            angular.forEach(items, function (item) {
                var valueToCheck, isDuplicate = false;

                for (var i = 0; i < newItems.length; i++) {
                    if (angular.equals(extractValueToCompare(newItems[i]), extractValueToCompare(item))) {
                        isDuplicate = true;
                        break;
                    }
                }
                if (!isDuplicate) {
                    newItems.push(item);
                }
            });
            items = newItems;
        }
        return items;
    };
});
//app.directive('starRating', function () {
//    return {
//        restrict: 'A',
//        template: '<ul class="rating">' +
//            '<li ng-repeat="star in stars" ng-class="star" ng-click="toggle($index)">' +
//            '\u2605' +
//            '</li>' +
//            '</ul>',
//        scope: {
//            ratingValue: '=',
//            max: '=',
//            onRatingSelected: '&'
//        },
//        link: function (scope, elem, attrs) {
//            var updateStars = function () {
//                scope.stars = [];
//                for (var i = 0; i < scope.max; i++) {
//                    scope.stars.push({
//                        filled: i < scope.ratingValue
//                    });
//                }
//            };
//            scope.toggle = function (index) {
//                scope.ratingValue = index + 1;
//                scope.onRatingSelected({
//                    rating: index + 1
//                });
//            };
//            scope.$watch('ratingValue', function (oldVal, newVal) {
//                if (newVal) {
//                    updateStars();
//                }
//            });
//        }
//    }
//});
app.controller('FeedBackCtrl', function ($scope, orderservice) {

    $scope.val = true;
    $scope.head = "";
    $scope.feedId = "";
    $scope.feedbackdata = [];
    $scope.feeHead = [];
    $scope.answerList = [];
    $scope.rating = 0;
    $scope.rat = [];
    $scope.getSelectedRating = function (outerIndex, innerIndex, rating) {
        $("#G" + outerIndex + "Q" + innerIndex + "R").val(rating);
    }
    $scope.range = function (n) {
        return new Array(n);
    };
    var str = "";

    orderservice.getHead().then(function success(d) {
        $scope.feeHead = d.data;
        $("#load").hide();
    }, function error(d) {
        console.log("Error in Feedback -> Feedback ");
    });

    $scope.LoadQuestion = function (feedbackId, done, headname) {
        if (done == '0') {
            $scope.head = headname;
            $scope.feedId = feedbackId;
            orderservice.getrecord(feedbackId).then(function (d) {
                $scope.feedbackdata = d.data;
              
            });
            $("#main").show();
            $("#ald").hide();
            $("#btn").show();
        }
    }

    $scope.LoadSQuestion = function (feedbackId, done, headname, batchId, SubCode) {
        if (done == '0') {
            $scope.head = headname;
            $scope.feedId = feedbackId;
            orderservice.getSubQuestion(feedbackId, batchId, SubCode).then(function (d) {
                $scope.feedbackdata = d.data;
            });
            $("#main").show();
            $("#ald").hide();
            $("#btn").show();
        }
    }
    $scope.LoadSQuestionLastSem = function (feedbackId, done, headname, batchId, SubCode,Session,EmpName,EmpId)
    {
        $scope.head = headname;
        $scope.feedId = feedbackId;
        orderservice.getSubQuestionLastSem(feedbackId, done, headname, batchId, SubCode, Session, EmpName, EmpId).then(function (d)
        {
            $scope.feedbackdata = d.data;
        });
        $("#main").show();
        $("#ald").hide();
        $("#btn").show();
    }
    $scope.FeedbackFill = function (group) {

        var cnt = 0;
        var ans = "";
        for (i = 0; i < group; i++) {
            for (j = 0; j < parseInt($('#quescount_' + i).text()); j++) {
                var reas = "";
                var id = $scope.feedbackdata[cnt].id;

                if ($scope.feedbackdata[cnt].AnswerType == "Radio") {
                    ans = $("input[name='G" + i + "Q" + j + "']:checked").val();
                    if (ans) {

                    }
                    else {
                        alert('Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                        var v = document.getElementsByName("G" + i + "Q" + j + "");
                        if (v != null) {
                            v[0].focus();
                        }
                        return false;
                    }
                }
                if ($scope.feedbackdata[cnt].AnswerType == "Check") {
                    var CheckValue = [];
                    $.each($("input[name='G" + i + "Q" + j + "']:checked"), function () {
                        CheckValue.push($(this).val());
                    });
                    ans = CheckValue.join(",");
                    if (ans == "") {
                        alert('Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                        var v = document.getElementsByName("G" + i + "Q" + j + "");
                        if (v != null) {
                            v[0].focus();
                        }
                        return false;
                    }

                }
                if ($scope.feedbackdata[cnt].AnswerType == "Text") {
                    ans = ($("#G" + i + "Q" + j + "I" + 0).val())
                    if (ans == "") {
                        alert('Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                        $("#G" + i + "Q" + j + "I" + 0).focus();
                        return false;
                    }
                }
                if ($scope.feedbackdata[cnt].AnswerType == "List") {

                    ans = ($("#G" + i + "Q" + j + "I" + 0).val())
                    if (ans == "? undefined:undefined ?") {
                        alert('Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                        $("#G" + i + "Q" + j + "I" + 0).focus();
                        return false;
                    }
                }
                if ($scope.feedbackdata[cnt].AnswerType == "Rank") {
                    ans = $("#G" + i + "Q" + j + "R").val();
                    reas = $("#REASON" + i + "Q" + j + "R").val();
                    if (ans == "") {
                        alert('Please Provide Your Response For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                        $("#G" + i + "Q" + j + "R").focus();
                        return false;
                    }
                    if (parseInt(ans) <= 2) {
                        if (reas == "" || reas == undefined || reas == null) {
                            alert('Please Provide Your Reason For : Question No - ' + (j + 1) + ' in `' + $("#Group_" + i).text() + '`');
                            $("#REASON" + i + "Q" + j + "R").val("");
                            $("#REASON" + i + "Q" + j + "R").focus();
                            return false;
                        }
                    }
                }
                //str += id + "~" + $scope.feedbackdata[cnt].Question + "~" + ans + "~" + $scope.feedbackdata[cnt].GroupName + "~" + $scope.feedbackdata[cnt].MaxPoint + "#";

                $scope.feedbackdata[cnt].Answer = ans;
                $scope.feedbackdata[cnt].FeedbackName = $scope.head;
                $scope.feedbackdata[cnt].FeedbaclId = $scope.feedId;
                $scope.feedbackdata[cnt].Reason = reas;
                $scope.answerList.push($scope.feedbackdata[cnt]);

                cnt++;

            }
        }
        if (confirm('Are You Sure To Submit Your Valuable Feedback ?')) {
            orderservice.insertdata($scope.feedbackdata).then(function (d) {
                if (d.data.toString().indexOf('Sorry') != -1) {
                    alert(d.data);
                } else {
                    orderservice.getHead().then(function (d2) {
                        $scope.feeHead = [];
                        $scope.feeHead = d2.data;
                    });
                    alert(d.data);

                    $("#main").hide();
                    $("#ald").show();
                    $("#btn").hide();
                }

            });
        }
    }

})

app.factory('orderservice', function ($http) {
    var fac = {};
    fac.getrecord = function (feedbackId) {
        return $http({
            method: "post",
            url: '/MyAccount/FeedbackStudent',
            params: { str: feedbackId }
        })
    },
    fac.getSubQuestion = function (feedbackId, batchId, SubCode) {
        return $http({
            method: "post",
            url: '/MyAccount/FeedbackSubjectQuestion',
            params: { str: feedbackId, bid: batchId, sCode: SubCode }
        })
    },
    fac.getSubQuestionLastSem = function (feedbackId, done, headname, batchId, SubCode, Session, EmpName, EmpId)
    {
        return $http({
            method: "post",
            url: '/MyAccount/FeedbackSubjectQuestionLastSem',
            params: { feedbackId: feedbackId, semtype: done, headname: headname, batchId: batchId, SubCode: SubCode, Session: Session, EmpName: EmpName, EmpId: EmpId }
        })
    },
        fac.insertdata = function (param1) {
            return $http({
                method: "post",
                url: '/MyAccount/InsertAnswer',
                data: JSON.stringify(param1),
                dataType: "json"
            })
        },
        fac.getHead = function () {
            return $http({
                method: "post",
                url: '/MyAccount/GetFeedbackHead',
            })
        }
    return fac;
})