app.filter('TitleCase', function () {
    return function (input) {
        if (input.indexOf(' ') !== -1) {
            var inputPieces,
                i;

            input = input.toLowerCase();
            inputPieces = input.split(' ');

            for (i = 0; i < inputPieces.length; i++) {
                inputPieces[i] = capitalizeString(inputPieces[i]);
            }

            return inputPieces.toString().replace(/,/g, ' ');
        }
        else {
            input = input.toLowerCase();
            return capitalizeString(input);
        }

        function capitalizeString(inputString) {
            return inputString.substring(0, 1).toUpperCase() + inputString.substring(1);
        }
    };
});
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
app.controller("timetable", function ($scope, myService) {
    $scope.isValid = true;
    $scope.timetable = [];
    $scope.timetableweek = [];
    $scope.details = [];
    $scope.fl = "No";

    $scope.getLecture = function (day, time) {
        if ($scope.timetableweek.filter(Result => Result.LecTime == time && Result.LecDate == day).length > 0) {
            $scope.fl = $scope.timetableweek.filter(Result => Result.LecTime == time && Result.LecDate == day)[0].InLec;
            return $scope.timetableweek.filter(Result => Result.LecTime == time && Result.LecDate == day)[0].Combine;
        }
        $scope.fl = "No";
        return 0;
    }
    $scope.getDetails = function (day, time) {
        $scope.details = [];
        if ($scope.timetableweek.filter(Result => Result.LecTime == time && Result.LecDate == day).length > 0) {
            $scope.details = $scope.timetableweek.filter(Result => Result.LecTime == time && Result.LecDate == day);
        }
    }

    var today = new Date();
    var strt = (today.getMonth() + 1) + "/" + today.getDate() + "/" + (today.getFullYear());
    $scope.td = strt;
    $("#dt").val(strt);
    $scope.loadR = function (ldate) {
        //$scope.timetable = [];
        //var Path = "/MyAccount/GetTimeTable";
        //var noP = {
        //    text: ldate
        //};
        //var feeSp = myService.UserLogin(noP, Path);
        //feeSp.then(function (d) {
        //    $scope.timetable = d.data;
        //});
        var Path = "/MyAccount/GetTimeTableWeek";
        var noP = "";
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function (d) {
            $scope.timetableweek = d.data;
            $("#load").hide();
            $("#body").show();
            console.log(d.data);
        });
    },
    $scope.loadR("");
    $scope.dateChange = function () {
        if ($("#dt").val() == "") {
            swal("Alert", "Please Select Date First");
            $("#dt").focus();
        } else {
            $scope.loadR($("#dt").val());
        }
    }
});