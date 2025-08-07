app.controller("counsellingCTRL", function ($scope, myService) {

    $scope.optionm = [
    { type: 'House Wife', selected: '1' },
    { type: 'Private Job', selected: '0' },
    { type: 'Government Job', selected: '0' },
    { type: 'Bussiness', selected: '0' },
    { type: 'Farmer', selected: '0' },
    { type: 'Self Employed', selected: '0'}];
    $scope.moccupation = "House Wife";

    $scope.optionp = [
    { type: 'Private Job', selected: '0' },
    { type: 'Government Job', selected: '0' },
    { type: 'Bussiness', selected: '0' },
    { type: 'Farmer', selected: '0' },
    { type: 'Self Employed', selected: '1' }];
    $scope.foccupation = "Self Employed";

    $scope.PurposeList = [];
    var Path = "/MyAccount/GetPurpose";
    var User = "";
    var getData = myService.UserLogin(User, Path);
    getData.then(function success(d) {
        $scope.PurposeList = d.data;
    }, function error(d) {
        console.log("Error in Counselling -> PurposeList Function");
    });
    $scope.purpose = "undefined";
    $(document).ready(function () {
        flatpickr("#appointDate", {
            enableTime: true,        // Enable time selection
            noCalendar: false,
            minDate: "today",// Show calendar
            maxDate: new Date().fp_incr(30), // 14 days from now
            dateFormat: "Y-m-d H:i", // Date and time format
            minTime: "09:00",        // Min time set to 9 AM
            maxTime: "17:00",
            defaultDate: "Y-m-d 13:45",// Max time set to 5 PM
            disable: [
                function (date) {
                    // Disable Saturdays and Sundays
                    return (date.getDay() === 0 || date.getDay() === 6);
                }
            ],
            time_24hr: false
        });
    });
    $scope.alertShown = false;
    $scope.validateAge = function () {
        $scope.alertShown = false;
        if ($scope.age < 18 && !$scope.alertShown) {
            alert('Age must be at least 18.');
            $scope.age = "";
            $scope.alertShown = true; // Only show the alert once

        }
        else if ($scope.age > 100 && !$scope.alertShown) {
            alert('Age must be no greater than 100.');
            $scope.age = "";
            $scope.alertShown = true; // Only show the alert once
        }
        else if ($scope.age >= 18 && $scope.age <= 100) {
            $scope.alertShown = false; // Reset when the age is valid
        }
    };
 
    $scope.counsellingClick = function () {
        if ($scope.alertShown) {
            return;
        }
        if ($scope.purpose == "undefined") {
            swal("Alert", "Please Select Counselling Purpose");
        } else {
            if (confirm("Are You Sure To Submit?")) {
                var Path = "/MyAccount/SubmitDetails";
                var DDetails = {
                    Age: $scope.age,
                    appointmentDate: $scope.appointDate,
                    Sdetails: $scope.sdetails,
                    Description: $scope.description,
                    Hobby: $scope.hobby,
                    Purpose: $scope.purpose,
                };
                var getData = myService.UserLogin(DDetails, Path);
                getData.then(function success(d) {
                    if (d.data.toString().indexOf("Ok:") != -1) {
                        $scope.age = ""; $scope.fage = ""; $scope.mage = ""; $scope.sibling = ""; $scope.sdetails = "";
                        $scope.description = ""; $scope.hobby = ""; $scope.purpose = ""; $scope.mname = "";
                        swal({
                            title: "Success",
                            text: d.data.toString().replace("Ok:", ""),
                            icon: "success",
                        })
                            .then((willDelete) => {
                                if (willDelete) {
                                    document.getElementById('tab-1').click();
                                }
                            });
                    } else {
                        swal({
                            title: "Alert",
                            text: d.data,
                            icon: "warning",
                        })
                    }
                }, function error(d) {
                    console.log("Error in Counselling -> counDelete Function");
                });
            }
            
        
        }
    }
    $scope.CounDetails = [];
    $scope.counStatus = function () {
        $scope.CounDetails = [];
        var Path = "/MyAccount/GetCounsellingDetails";
        var noP = "";
        var getData = myService.UserLogin(noP, Path);
        getData.then(function success(d) {
            console.log("result=",d)
            $scope.CounDetails = d.data.list2;
            
        }, function error(d) {
            console.log("Error in Counselling -> counStatus Function");
        });
    };
    $scope.counDelete = function (id) {
        swal({
            title: "Are you sure to delete request ?",
            text: "Once deleted, you will not be able to recover this !",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
        .then((willDelete) => {
            if (willDelete) {
                var Path = "/MyAccount/DeleteCounselling";
                var User = {
                    Username: id,
                };
                var getData = myService.UserLogin(User, Path);
                getData.then(function success(d) {
                    swal("Counselling request deleted successfully !", {
                        icon: "success",
                    });
                    $scope.counStatus();
                }, function error(d) {
                    console.log("Error in Counselling -> counDelete Function");
                });
            } else {
                //swal("Your imaginary file is safe!");
            }
        });
    }
    $("#tab-1").click(function () {
        $scope.counStatus();
    });
});