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
    
    $scope.BasicRec = [];
    $scope.Ltype = [];
    $scope.Lvalided = [];
    $scope.msg = "";
    $scope.submit = true;
    $scope.Adetails = [];
    $scope.APer = [];
    $scope.chk = [];
    $scope.summery = [];
    $scope.LeaveDetails = [];
    
    $scope.LoadRestriction = function () {
        var User = "";
        var Path = "/LeaveRequest/CheckRestriction";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            //console.log(d.data);
            if (d.data.toString().indexOf("Ok:") != -1)
                window.location = d.data.toString().replace("Ok:", "");
            else {
                $scope.BasicRec = d.data;
                if ($scope.BasicRec[0].Color=='Green') {
                    daterg($scope.BasicRec[0].DateFrom, $scope.BasicRec[0].DateTo);
                }
            }
        });
    }

    $scope.LoadRestriction();
    $scope.LeavType = function () {
        $scope.APer = [];
        $scope.Adetails = [];
        $scope.validMsg = "";
        $scope.validMsg2 = "";
        $scope.ngsibtype1="";
        $("#myto").val("");
        $("#myfrom").val("");
        var txt = $('#leavecate :selected').text();
        if (txt.toString() == "Partial") {
            $("#myto").hide();
            $("#to").hide();
        } else {
            $("#myto").show();
            $("#to").show();
        }

        var P1 = {
            Text: $('#leavecate :selected').text()
        };
        var Path = "/LeaveRequest/LoadLeaveType";
        var getData1 = myService.UserLogin(P1, Path);
        getData1.then(function (d) {
            $scope.Ltype = [];
            $scope.Ltype = d.data;
            daterg($scope.BasicRec[0].DateFrom, $scope.BasicRec[0].DateTo);
        });
    },
    $scope.LeavTypeChange = function () {
        $scope.APer = [];
        $scope.Adetails = [];
        $scope.CList = [];
        $scope.validMsg = "";
        $scope.validMsg2 = "";
        $("#myto").val("");
        $("#myfrom").val("");
        $scope.lty = $('#ngsibtype1 :selected').text();
        var P2 = {
            Text: $('#ngsibtype1 :selected').val(),
            Value: $('#leavecate :selected').text()
        };
        var Path = "/LeaveRequest/LeaveTypeChanged";
        var getData2 = myService.UserLogin(P2, Path);
        getData2.then(function (d) {
            $scope.msg = d.data.alt;
            $scope.CList = d.data.cList;
            daterg($scope.BasicRec[0].DateFrom, $scope.BasicRec[0].DateTo);
        });
    },
    $scope.EventTypeChange = function () {
        var a = $("#cuturalEventType :selected").val().split('#');
        daterg(a[3], a[4]);
    },
    $scope.startChange = function () {
        $scope.APer = [];
        $scope.Adetails = [];
        $scope.validMsg2 = "";
        $("#myto").val("");
        if ($('#leavecate :selected').text()=="") {
            swal("Please Select Leave Category First");
            $("#myfrom").val("");
            $("#leavecate").focus();
            return false;
        }
        if ($('#ngsibtype1 :selected').text() == "") {
            swal("Please Select Leave Type First");
            $("#myfrom").val("");
            $("#ngsibtype1").focus();
            return false;
        }
        if ($('#leavecate :selected').text() == "Partial") {
            $scope.valided();
        }
    };
    $scope.dateToChnage = function () {
        //alert();
        $scope.APer = [];
        $scope.Adetails = [];
        $scope.validMsg2 = "";
        if ($('#leavecate :selected').text() == "") {
            swal("Please Select Leave Category First");
            $("#myfrom").val("");
            $("#myto").val("");
            $("#leavecate").focus();
            return false;
        }
        if ($('#ngsibtype1 :selected').text() == "") {
            swal("Please Select Leave Type First");
            $("#myfrom").val("");
            $("#myto").val("");
            $("#ngsibtype1").focus();
            return false;
        }
        var str = $('#ngsibtype1 :selected').val().split('#')[2];
        var cald = $("#myDays").val();
        if ($("#myfrom").val() != "" && $("#myto").val() != "") {
            if (parseInt(cald) < parseInt(str)) {
                $("#myto").val("");
                swal("Alert", "Sorry! You Can Apply " + $('#ngsibtype1 :selected').text() + " Leave Atleast For " + str + " Days...");
                return false;
            } else if (parseInt(cald) > parseInt($('#ngsibtype1 :selected').val().split('#')[3])) {
                $("#myto").val("");
                swal("Alert", "Sorry! You Can Apply " + $('#ngsibtype1 :selected').text() + " Leave Atmost For " + $('#ngsibtype1 :selected').val().split('#')[3] + " Days...");
                return false;
            } else {
                if ($('#leavecate :selected').text() == 'Full Day') {
                    $scope.valided();
                }
            }
        }
    };
    $scope.valided = function () {
        var P2 = {
            LeaveCat: $('#leavecate :selected').text(),
            LeaveType: $('#ngsibtype1 :selected').val(),
            DateFrom: $('#myfrom').val(),
            DateTo: $('#myto').val()
        };
        var Path = "/LeaveRequest/LeaveValidate";
        var getData2 = myService.UserLogin(P2, Path);
        getData2.then(function (d) {
            $scope.validMsg = d.data.valmsg;
            console.log($scope.validMsg);
            if ($scope.validMsg == "success") {
                $scope.LoadAP();
                var s = $('#myfrom').val().split('/');
                $scope.capAP = s[1] + "." + s[0] + "." + s[2];
            }
        });
    }
    $scope.LoadAP = function () {
        var P2 = {
            LeaveCat: $('#leavecate :selected').text(),
            LeaveType: $('#ngsibtype1 :selected').val(),
            DateFrom: $('#myfrom').val(),
            DateTo: $('#myto').val()
        };
        var Path = "/LeaveRequest/LoadAttendanceForLeave";
        var getData3 = myService.UserLogin(P2, Path);
        getData3.then(function (d) {
            $scope.APer = [];
            $scope.Adetails = [];
            $scope.validMsg2 = d.data.altmsgv;
            if (d.data.altmsgv.toString().indexOf("Sorry") != -1) {
                $scope.submit = false;
            } else {
                $scope.submit = true;
            }
            $scope.APer = d.data.aplist;
            $scope.Adetails = d.data.adlist;
            //console.log($scope.validMsg2);
            //console.log(d.data.adlist);
            //console.log(d.data.aplist);
        });
    }
    $scope.ApplyLeave = function () {
        var notselect = "yes";
        var atendD = [];
        var atendP = [];
        
        for (var i = 0; i < $scope.Adetails.length; i++) {
            if ($scope.Adetails[i].check) {
                atendD.push($scope.Adetails[i]);
                notselect = "no";
            }
        }
        for (var i = 0; i < $scope.APer.length; i++) {
            atendP.push($scope.APer[i]);
        }
        
        if (notselect == "yes" && $scope.Adetails.length>0) {
            swal("Alert", "Please Select Date(s)/Lecture(s) To Submit Leave Request...");
            return false;
        }
        var fileName = document.getElementById("FileUpload1").value;
        var fileExtension = fileName.substr((fileName.lastIndexOf('.') + 1));
        
        if (fileExtension.toUpperCase() != 'PDF') {
            swal("Alert",'Please Provide Valid *.pdf File Only...');
            return false;
        }
        if ($('#leavecate :selected').text() == "Partial") {
            if ($('#myfrom').val() == "") {
                swal("Alert", 'Please Select Leave Date ...');
                return false;
            }
        } else {
            if ($('#myto').val() == "") {
                swal("Alert", 'Please Select Leave To Date ...');
                return false;
            }
        }
        if ($('#txt_remark').val()=="") {
            swal("Alert", 'Please Provide Leave Description...');
            return false;
        }
        if ($scope.ngsibtype1.indexOf('Cultural Event') != -1) {
            if ($('#cuturalEventType :selected').text() == "") {
                swal("Alert", 'Please Select Cultural Event Type');
                return false;
            }
        }
        
        swal({
            title: "Are you sure apply ?",
            text: "",
            icon: "warning",
            buttons: true,
            dangerMode: true,
        })
        .then((willDelete) => {
            if (willDelete) {
                var P2 = {
                    LeaveCat: $('#leavecate :selected').text(),
                    LeaveType: $('#ngsibtype1 :selected').val(),
                    DateFrom: $('#myfrom').val(),
                    DateTo: $('#myto').val(),
                    ADetailsStr: atendD,
                    APerStr: atendP,
                    DocExt: fileExtension,
                    Remark: $("#txt_remark").val(),
                    EventDetails: $("#cuturalEventType").val()
                };
                var Path = "/LeaveRequest/SubmitRequest";
                var getData3 = myService.UserLogin(P2, Path);
                getData3.then(function (d) {
                    if (d.data.toString().indexOf("Successfully") != -1) {
                        swal("Success", d.data, "success");
                        $scope.submit = false;
                        $("#formDiv").hide();
                        FileUploadToServer();
                        $scope.Adetails = [];
                        $scope.APer = [];
                        $("#txt_remark").val("");
                        $("#myfrom").val("");
                        $("#myto").val("");
                        
                        $scope.showLeaveEntry();
                        $scope.showLeaveSummery();
                    } else {
                        swal(d.data);
                        
                    }
                }, function error(d) {
                    console.log(d.data);
                });
            } 
        });    
    }
   
    $scope.deleteLeave = function (id) {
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
                var Path = "/LeaveRequest/DeleteLeave";
                var getData3 = myService.UserLogin(P2, Path);
                getData3.then(function (d) {
                    $("#formDiv").show();
                    swal("Success", d.data, "success");
                    $scope.showLeaveEntry();
                    $scope.LoadRestriction();
                });
            }
        });
    }

    $scope.showLeaveEntry = function () {
        $("#load").show();
        var User = "";
        var Path = "/LeaveRequest/RequestDetails";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.LeaveDetails = d.data;
            $("#load").hide();
        });
    },
    $scope.showLeaveEntry();
    $scope.semcount = function (param) {
        const categories = [...new Set($scope.summery.filter(Result => Result.Session == param).map(Result => Result.Semester))];
        return categories.length;

    },
    $scope.leavevalue = function (ses, sem, lvtype) {
        if ($scope.summery.filter(Result => Result.Session == ses && Result.Semester == sem && Result.LeaveType == lvtype).length > 0)
            return $scope.summery.filter(Result => Result.Session == ses && Result.Semester == sem && Result.LeaveType == lvtype)[0].Days;
        return 0;
    },
    $scope.getsum = function (ses, sem, lvtype, type) {
        if (type == 1) {
            const categories = [...new Set($scope.summery.filter(Result => Result.LeaveType == lvtype).map(Result => Result.Days))];
            return categories.reduce(function (a, b) { return parseInt(a) + parseInt(b); }, 0);
        }
        else {
            if (type == 2) {
                const categories = [...new Set($scope.summery.filter(Result => Result.Session == ses && Result.Semester == sem).map(Result => Result.Days))];
                return categories.reduce(function (a, b) { return parseInt(a) + parseInt(b); }, 0);
            }
            else {
                const categories = [...new Set($scope.summery.map(Result => Result.Days))];
                return categories.reduce(function (a, b) { return parseInt(a) + parseInt(b); }, 0);
            }
        }
        return type;
    },
    $scope.semsessionlist = function () {
        const categories = [...new Set($scope.summery.map(Result => Result.Session+'#'+Result.Semester))];
        return categories.sort();
    },
    $scope.showLeaveSummery = function () {
        var User = "";
        var Path = "/LeaveRequest/LeaveSummeryDetails";
        var getData = myService.UserLogin(User, Path);
        getData.then(function (d) {
            $scope.summery = d.data;
        });
    },
    $scope.showLeaveSummery();
    $scope.printLeave = function (id) {
        openMyPayPopUp("/LeaveRequest/PrintLeaveDeatils?MyKey=" + id, 0, 0);
    }
    document.getElementById("myfrom").onchange = function () {
        $scope.startChange();
    }
    document.getElementById("myto").onchange = function () {
        $scope.dateToChnage();
    }
    $scope.openP = function (url) {
        PopUpOpen(url,0,0);
    }
});


var today = new Date();
var start = (today.getMonth() + 1) + "/" + today.getDate() + "/" + (today.getFullYear() - 3);
var start2 = (today.getMonth() + 1) + "/" + today.getDate() + "/" + today.getFullYear();

function daterg(from, to) {
    $("#myfrom").val("");
    $("#myto").val("");
   
    d_range_s.datepicker("setStartDate", from);
    d_range_e.datepicker("setStartDate", from);

    d_range_s.datepicker("setEndDate", to);
    d_range_e.datepicker("setEndDate", to);
    
}

var d_range = $('#date-range').datepicker({
    toggleActive: true,
    autoclose: true,
    startDate: start,
    endDate: start,
    pickTime: true,
    //todayHighlight: true
});

$('#date-range').datepicker().on("changeDate", function (e, picker) {
    //$('#date-range').datepicker("setDate", null);
    $('#date-range').on('click', function () {
        dates.attr('value', '');
        $("input[id$='myfrom']").datepicker("option", "maxDate", null);
        $("input[id$='myto']").datepicker("option", "minDate", null);
    });
    CalDays();
});

var d_range_s = $("#myfrom").datepicker();
var d_range_e = $("#myto").datepicker();
function CalDays() {
    if (document.getElementById("myfrom").value.toString().length > 0 && document.getElementById("myto").value.toString().length > 0) {
        var date1 = new Date(document.getElementById("myfrom").value);
        var date2 = new Date(document.getElementById("myto").value);
        var timeDiff = Math.abs(date2.getTime() - date1.getTime());
        var diffDays = Math.ceil(timeDiff / (1000 * 3600 * 24)) + 1;
        document.getElementById("myDays").value = diffDays;
    }
    else {
        document.getElementById("myDays").value = "0";
    }
}

function FileUploadToServer() {
    var fileUpload = $("#FileUpload1").get(0);
    var files = fileUpload.files;
    var test = new FormData();
    for (var i = 0; i < files.length; i++) {
        test.append(files[i].name, files[i]);
    }
    $.ajax({
        url: "/ImageUpload.ashx?type=LeaveRequest",
        type: 'POST',
        data: test,
        cache: false,
        contentType: false,
        processData: false,
        success: function (file) {
            if (file == "Success") {
                $('#FileUpload1').val("");
            }
            else {
                //alert(file);
                console.log(file);
            }
        },
        error: function (err) {
            alert("Sorry!! Some Error Occurred During File Processing. Try Again...");
            console.log(err);
        }
    });
}



