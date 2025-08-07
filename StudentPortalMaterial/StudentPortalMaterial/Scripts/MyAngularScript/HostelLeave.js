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
app.controller("leaveCtrl", function ($scope, myService) {
    $scope.Ltype = [];
    $scope.Lvalided = [];
    $scope.msg = "";
    $scope.submit = true;
    $scope.summery = [];
    $scope.LeaveDetails = [];
    $scope.LeaveH = [];
    
    document.getElementById("leaveType").onchange = function () {
        if (document.getElementById("leaveType").value === 'Outing') {
            document.getElementById('hosteltodate').value = "";
            document.getElementById('hosteltodate').value = document.getElementById('hostelfromdate').value;
            document.getElementById('hosteltodate').disabled = true;
        } else {
            document.getElementById('hosteltodate').disabled = false;
        }
    }
    $scope.checkHostel = function () {
        $("#load").show();
        var User = "";
        var Path = "/Hostel/checkHosteler";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.chHostel = d.data.isH;
            if (d.data.isH.toString() == "Yes") {
                $("#hostel").show();
                $scope.LeaveH = d.data.listh;
            }
            $("#load").hide();
        });
    }
    $scope.checkHostel();
    $scope.hostelLeave = function () {
        
        var user = {
            LeaveType: $scope.nghosleavetype,
            Place: $("#outingPlace").val(),
            DateFrom: $("#hostelfromdate").val(),
            DateTo: $("#hosteltodate").val(),
            Purpose: $("#purpose").val(),
            LocalGNo: $("#localGContactNo").val(),
            LocalGAdd: $("#txt_subject").val(),
            Application: $("#application").val(),
            TimeFrom: $("#fromTime").val(),
            TimeTo: $("#toTime").val()
        }
        swal({
            title: "Are You Sure To Apply ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
        .then((willDelete) => {
            if (willDelete) {
                $("#loadS").show();
                var Path = "/Hostel/HostelLeaveApply";
                var getData = myService.UserLogin(user, Path);
                getData.then(function (d) {
                    if (d.data.toString().indexOf("Sorry") != -1) {
                        swal("Alert", d.data.split('#')[0]);
                        console.log(d.data.split('#')[1]);
                    }
                    else {
                        swal("Success", d.data, "success");
                        $scope.checkHostel();
                        $scope.nghosleavetype = "";
                        $("#outingPlace").val(""),
                        $("#hostelfromdate").val(""),
                        $("#hosteltodate").val(""),
                        $("#purpose").val(""),
                        $("#localGContactNo").val(""),
                        $("#txt_subject").val(""),
                        $("#application").val(""),
                        $("#fromTime").val(""),
                        $("#toTime").val("")
                    }
                    $("#loadS").hide();
                });
            }
        });
        
    }
   
    $scope.showLeaveEntry = function () {
        var User = "";
        var Path = "/Hostel/RequestDetails";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.LeaveDetails = d.data;
        });
    },
    $scope.showLeaveEntry();
   
    $scope.deleteHostelLeave = function (id) {
        
           swal({
            title: "Are you sure to delete ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
        .then((willDelete) => {
            if (willDelete) {
                var P2 = {
                    Text:id
                };
                $("#loadD").show();
                var Path = "/Hostel/DeleteHostelLeaveFn";
                var getData3 = myService.UserLogin(P2, Path);
                getData3.then(function (d) {
                    if (d.data.toString().indexOf("Sorry") != -1) {
                        swal("Alert",d.data);
                    }
                    else {
                        swal("Success", d.data, "success");
                        $scope.checkHostel();
                    }
                    $("#loadD").hide();
                });
            }
        });
    }
  
});


function daterg(from, to) {
    alert(from +"    "+to);
    d_range_s.datepicker("setStartDate", from);
    d_range_e.datepicker("setStartDate", from);

    d_range_s.datepicker("setEndDate", to);
    d_range_e.datepicker("setEndDate", to);
}
var today = new Date();
var start = (today.getMonth() + 1) + "/" + today.getDate() + "/" + (today.getFullYear() - 3);
var start2 =(today.getMonth() + 1) + "/" +  today.getDate() + "/" + today.getFullYear();

var d_range = $('#date-range').datepicker({
    toggleActive: true,
    autoclose: true,
    startDate: start,
    endDate: start,
    pickTime: true,
    todayHighlight: true
});

var d_rangefrom_hostel = $('#hostelfromdate').datepicker({
    toggleActive: true,
    autoclose: true,
    startDate: start2,
    todayHighlight: true
});
var d_rangeto_hostel = $('#hosteltodate').datepicker({
    toggleActive: true,
    autoclose: true,
    startDate: start2,
    todayHighlight: true
});


document.getElementById("hostelfromdate").onchange = function () {
    if (document.getElementById("leaveType").value === 'Outing') {
        document.getElementById('hosteltodate').value = document.getElementById('hostelfromdate').value;
        document.getElementById('hosteltodate').disabled = true;
    } else {
        document.getElementById('hosteltodate').disabled = false;
        calHostel();
    }

    
};
document.getElementById("hosteltodate").onchange = function () {
   
    calHostel();
}
document.getElementById("fromTime").onchange = function () {
    var ss = document.getElementById("fromTime").value.split(':'); 
    if (parseInt(ss[0]) <= 3 || parseInt(ss[0]) > 19) {
        swal('Time Allow For Leave/Outing In Between 3:59 To 19:59');
        document.getElementById("fromTime").value = "";
        document.getElementById("fromTime").focus();
    } else {
        calTime();
    }
}
document.getElementById("toTime").onchange = function () {
    var ss1 = document.getElementById("toTime").value.split(':');
    if (parseInt(ss1[0]) <= 3 || parseInt(ss1[0]) > 19) {
        swal('Time Allow For Leave/Outing In Between 3:59 To 19:59');
        document.getElementById("toTime").value = "";
        document.getElementById("toTime").focus();
    }else {
        calTime();
    }
}
function calTime() {
    if (document.getElementById("leaveType").value === "Outing") {
        if (document.getElementById("fromTime").value != "" && document.getElementById("toTime").value != "") {
            var ss = document.getElementById("fromTime").value.split(':');
            var ss1 = document.getElementById("toTime").value.split(':');
            if (parseInt(ss[0]) > parseInt(ss1[0])) {
                swal("To Time Less Than From Time. Please Select Valid Time Period");
                document.getElementById("toTime").value = "";
            }
        }
    }

}
function calHostel() {
    var fromdt=document.getElementById("hostelfromdate").value;
    var todt = document.getElementById("hosteltodate").value;
    if(fromdt!='' && todt!=''){
        var d1 = new Date(fromdt);
        var d2 = new Date(todt);
        var dy = (d2 - d1) / (1000 * 60 * 60 * 24);
        
        if(parseInt(dy)<=0){
            swal('To Date Always Be Greater Than To Date. Please Select Valid Date');
            document.getElementById("hosteltodate").value = "";
        }
    }
}

