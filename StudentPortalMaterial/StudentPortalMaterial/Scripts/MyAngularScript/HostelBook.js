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
app.directive('bsPopover', function () {
    return function (scope, element, attrs) {
        element.find("a[rel=popover]").popover({ placement: 'bottom', html: 'true' });
    };
});
app.service("sampleService", function () {
    this.user = { hostelM: '', roomnoM: '', bednoM: '', seaterM: '', floorM: '', hosteltypeM: '', hid: '' }
    this.rule = [];
    this.FeeAmount = "";
    this.showAlert = "No";
    this.alertMessage = "";
    this.pIndex = 0;
});
app.controller("bookingCtrl", function ($scope, myService, sampleService, $rootScope) {

    $scope.list = [];
    $scope.hlist = [];
    $scope.slist = [];
    $scope.lrule = [];
    $scope.seat = {};
    $scope.call = -1;
    //$scope.amt = "0";
    $scope.b = "";
    $scope.waittbl="No"
    $scope.wlist = [];
    $scope.showPopover = false;
    $scope.wait = [];
    $scope.msg = "";
    $scope.msgHeader = "";
    $scope.refTime = 0;
    $scope.refTimeTemp = 0;
    var pageInterVal = "";
    var timerInterval = "";
    $scope.getB = function () {
        var Path = "/Hostel/GetHostelBasic";
        var noP = "";
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function success(d) {
            if (d.data.toString() === "Logout") {
                location.reload(true);
            }
            $scope.list = d.data.list;
            $scope.hlist = d.data.hlist;
            $scope.lrule = d.data.rule;
            $scope.b = d.data.barred;
            $scope.msg = d.data.MsgText;;
            $scope.msgHeader = d.data.MsgCat;
            $scope.refTime = d.data.time;
            $scope.refTimeTemp = angular.copy($scope.refTime);
            $("#load").hide();            
            if ($scope.msgHeader == 'Ok')
            {
                if ($scope.hlist.length == 0 && $scope.list.length == 0) {
                    $("#bookAlert").show();
                }
                if ($scope.hlist.length > 0) {
                    $("#mainw").show();
                }
            }
            
            //Refresh the page
            
            if (parseInt($scope.refTime) > 0) {
                timerInterval = setInterval(function () {
                    $scope.refTimeTemp = angular.copy(parseInt($scope.refTimeTemp) - 1);
                    if (parseInt($scope.refTimeTemp) <= 0) {
                        clearInterval(this);
                        location.reload(true);
                    }
                    $("#sTime").text($scope.refTimeTemp);
                }, 1000);
            }

            //var today = new Date();
            //var date = today.getFullYear() + '-' + (today.getMonth() + 1) + '-' + today.getDate();
            //const second = 1000,
            //      minute = second * 60,
            //      hour = minute * 60,
            //      day = hour * 24;
            //let countDown = new Date('Sep 30, 2020 00:00:00').getTime(),
            //    x = setInterval(function () {
            //        let now = new Date().getTime(),
            //            distance = countDown - now;
            //        document.getElementById('days').innerText = Math.floor(distance / (day)),
            //          document.getElementById('hours').innerText = Math.floor((distance % (day)) / (hour)),
            //          document.getElementById('minutes').innerText = Math.floor((distance % (hour)) / (minute)),
            //          document.getElementById('seconds').innerText = Math.floor((distance % (minute)) / second);
            //    }, second)



            

        }, function error(d) {
            console.log("Error in HostelBooking -> loadB Function");
        });
    }
    
    $scope.getB();
    $rootScope.$on("LoadBasic", function () {
        $scope.getB();
    });
    $scope.checkAvailable = function (indx,pindex) {
        if (true) {
            $scope.parentIndx = pindex;
            $("#load_" + indx).show();
            $scope.hlist[pindex].rm = "";
            var Path = "/Hostel/GetHostelSeat";
            var noP = {
                Hostel: $("#hostel_" + indx).text(),
                HostelType: $("#hosteltype_" + indx).val(),
                Seater: $("#seater_" + indx + " option:selected").val(),
            };
            var feeSp = myService.UserLogin(noP, Path);
            feeSp.then(function success(d) {

                if (d.data.toString() === "Logout") {
                    location.reload(true);
                }

                $scope.seat[pindex] = d.data;
                $("#load_" + indx).hide();
            }, function error(d) {
                console.log("Error in HostelBooking -> checkAvailable Function");
            });
        }
    }

    $scope.HostelChkClick = function (type, hostel, vl) {
        angular.forEach($scope.hlist, function (value, key) {
            if (type === 'Hostel') {
                if (value.Hostel === hostel) {
                    if (vl == true)
                        value.HostelF = false;
                    else
                        value.HostelF = true;
                }
            }
            if (type === 'HostelType') {
                if (value.HostelType === hostel) {
                    if (vl == true)
                        value.HostelTypeF = false;
                    else
                        value.HostelTypeF = true;
                }
            }
        });
    }

    $scope.booknowClk = function (Hostel, RoomNo, Seater, BedNo, Floor, HostelType, Hidp) {        
        
        sampleService.user.hostelM = Hostel;
        sampleService.user.roomnoM = RoomNo;
        sampleService.user.bednoM = BedNo;
        sampleService.user.seaterM = Seater;
        sampleService.user.floorM = Floor;
        sampleService.user.hosteltypeM = HostelType;
        sampleService.user.hid = Hidp;
        sampleService.rule = $scope.lrule;
        sampleService.pIndex = $scope.parentIndx;

        $("#cpatchaTextBox").val("");
        createCaptcha();
        
        var Path = "/Hostel/GetHostelFee";
        var noP = {
            HostelType: HostelType,
            Seater: Seater,
            hid: $scope.hid = Hidp,
            Hostel: Hostel
        };
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function success(d) {
            if (d.data.toString().indexOf('Sorry') != -1) {                              
                sampleService.showAlert = "Yes";
                sampleService.alertMessage = d.data;
                //alert(sampleService.showAlert + "#" + d.data);
                $scope.$emit("MyFunction");
                $scope.getB();
            }
            else {
                sampleService.FeeAmount = d.data;
                $scope.$emit("MyFunction");
                sampleService.showAlert = "No";
            }
        }, function error(d) {
            console.log("Error in HostelBooking -> booknowClk Function");
        });
        
    }
    $scope.getwait = function () {
        $scope.$emit("LoadWaitList");
       
    }
    $scope.deletePendingTemp = function () {
        if (confirm("Are You Sure To Proceed ?")) {
            var Path = "/Hostel/deleteTempRecord";
            var noP = {};
            var feeSp = myService.UserLogin(noP, Path);
            feeSp.then(function success(d) {
                if (d.data.toString() === "Logout") {
                    location.reload(true);
                    return false;
                }
                alert(d.data);
                location.reload(true);
            }, function error(d) {
                console.log("Error in HostelBooking -> deletePendingTemp Function");
            });
        }
    }
});

app.controller("bookingCtrlModal", function ($scope, myService, sampleService, $rootScope) {
    
    $scope.lrule = [];
    $scope.amt = "0";
    $scope.b = "";
    $scope.waittbl = "No"
    $scope.wlist = [];
    $scope.showPopover = false;
    $scope.wait = [];
    $scope.showAlert2 = "No";
    $scope.payble = 0;
    $scope.prevBalance = 0;
    
    $rootScope.$on("MyFunction", function () {
        
       $scope.hostelM= sampleService.user.hostelM;
       $scope.roomnoM = sampleService.user.roomnoM;
       $scope.bednoM = sampleService.user.bednoM;
       $scope.seaterM = sampleService.user.seaterM;
       $scope.floorM = sampleService.user.floorM;
       $scope.hosteltypeM = sampleService.user.hosteltypeM;
       $scope.hid = sampleService.user.hid;
       $scope.lrule = sampleService.rule;
       $scope.amt = sampleService.FeeAmount;
       $scope.parentIndx=sampleService.pIndex;
       $scope.showAlert2 = sampleService.showAlert;
       $scope.alertMessage2 = sampleService.alertMessage;        
       if (parseInt($scope.amt.split('$')[3]) <= 0) {
           $scope.payble = 0;
       } else {
           $scope.payble = parseInt($scope.amt.split('$')[3]);
       }
       
       if ($scope.amt.split('$')[2].toString().indexOf('-')!=-1) {
           $scope.prevBalance = -(parseInt($scope.amt.split('$')[2]));
          
       } else {
           $scope.prevBalance = parseInt($scope.amt.split('$')[2]);
          
       }

    });
    $scope.pay = function () {

        //var chk = 0;
        //var items = document.getElementsByName('chk');
        //var selectedItems = 0;
        //for (var i = 0; i < items.length; i++) {
        //    if (items[i].type == 'checkbox' && items[i].checked == true)
        //        selectedItems = selectedItems + 1;
        //}
        //if ($scope.lrule.length != selectedItems) {
        //    alert("Please Read All The Hostel Rules And Accept");
        //    return false;
        //}
        if ($scope.Checkbox1 == "NO" || $scope.Checkbox1 == undefined) {
            alert("Please Check In Agreement");
            return false;
        }
        if (document.getElementById("cpatchaTextBox").value == "") {
            alert("Please Enter Valid Captcha");
            document.getElementById("cpatchaTextBox").focus();
            return false;
        }
        if (validateCaptcha() === "success") {
            if (confirm("Are You Sure To Pay For Booking Hostel ?")) {
                var Path = "/Hostel/PayNow";
                var noP = {
                    HostelType: $scope.hosteltypeM,
                    Seater: $scope.seaterM,
                    hid: $scope.hid,
                    Hostel: $scope.hostelM,
                };
                var feeSp = myService.UserLogin(noP, Path);
                feeSp.then(function success(d) {
                    if(d.data.toString()==="Logout"){
                        location.reload(true);
                    }
                    if (d.data.toString().indexOf('Ok:') != -1) {
                        openMyPayPopUp(d.data.toString().replace("Ok:", ""), 0, 0);
                        $("#close").click();
                        window.location = "/FeeSubmit/RedirectRequest";
                    }
                    else {
                        //$scope.seat[$scope.parentIndx] = "";
                        $("#minus_" + $scope.parentIndx)[0].click();
                        $("#close").click();
                        $scope.$emit("LoadBasic");
                        alert(d.data);
                    }
                }, function error(d) {
                    console.log("Error in HostelBooking -> PayNow Function");
                });
            }
        } else {
            alert("Please Enter Valid Captcha");
            createCaptcha();
            document.getElementById("cpatchaTextBox").value = "";
            document.getElementById("cpatchaTextBox").focus();
            return false;
        }

    }
    $scope.booknow = function () {

        //var chk = 0;
        //var items = document.getElementsByName('chk');
        //var selectedItems = 0;
        //for (var i = 0; i < items.length; i++) {
        //    if (items[i].type == 'checkbox' && items[i].checked == true)
        //        selectedItems = selectedItems + 1;
        //}
        //if ($scope.lrule.length != selectedItems) {
        //    alert("Please Read All The Hostel Rules And Accept");
        //    return false;
        //}
        if ($scope.Checkbox1 == "NO" || $scope.Checkbox1 == undefined) {
            alert("Please Check In Agreement");
            return false;
        }
        if (validateCaptcha() === "success") {
            if (confirm("Are You Sure To Book This Hostel ?")) {
                var Path = "/Hostel/BookHostelOffline";
                var noP = {
                    HostelType: $scope.hosteltypeM,
                    Seater: $scope.seaterM,
                    hid: $scope.hid,
                    Hostel: $scope.hostelM,
                };
                var feeSp = myService.UserLogin(noP, Path);
                feeSp.then(function success(d) {
                    if (d.data.toString() === "Logout") {
                        location.reload(true);
                        return;
                    }
                    if (d.data.toString().indexOf('Sorry') == -1) {
                        $("#close").click();
                        $scope.$emit("LoadBasic");
                        alert(d.data);
                    }
                    else {
                        $("#close").click();
                        $scope.$emit("LoadBasic");
                        alert(d.data);
                    }
                }, function error(d) {
                    console.log("Error in HostelBooking -> paywait Function");
                });
            }
        }
        else {
            alert("Please Enter Valid Captcha");
            createCaptcha();
            document.getElementById("cpatchaTextBox").value = "";
            document.getElementById("cpatchaTextBox").focus();
            return false;
        }
    }
    $rootScope.$on("LoadWaitList", function () {
        $scope.getwait();
    });
   
    $scope.getwait = function () {
        
        var Path = "/Hostel/GetWait";
        var noP = "";
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function success(d) {
            $scope.wlist = d.data.list;
            $scope.wait = d.data.waitlist;
            if ($scope.wait.length > 0) {
                $scope.waittbl = "Yes";
            }
            $("#loadw").hide();

        }, function error(d) {
            console.log("Error in HostelBooking -> GetWait Function");
        });
    }
    $scope.addlist = function () {
        if ($scope.hostelW == undefined) {
            alert("Please Select Hostel");
            return false;
        }
        if ($scope.typeW == undefined) {
            alert("Please Select Hostel Type");
            return false;
        }
        if ($scope.floorW == undefined) {
            alert("Please Select Floor");
            return false;
        }
        if ($scope.seaterW == undefined) {
            alert("Please Select Seater");
            return false;
        }
        var ff = "No";
        angular.forEach($scope.wait, function (cb, index) {
            if (cb.hostel === $scope.hostelW && cb.type === $scope.typeW && cb.floor === $scope.floorW && cb.seater === $scope.seaterW) {
                ff = "Yes";
                return false;
            }
        });
        if (ff == "Yes") {
            alert("Duplicate Entry.Try Another");
            return false;
        }
        if ($scope.wait.length == 4) {
            alert("Sorry ! Maximum 4 Hostel Preference Allowed");
            return false;
        }
        var Path = "/Hostel/GetHostelFee";
        var noP = {
            HostelType: $scope.typeW,
            Seater: $scope.seaterW,
        };
        var feeSp = myService.UserLogin(noP, Path);
        feeSp.then(function success(d) {
            if (d.data.toString().indexOf('Sorry') != -1) {
                alert(d.data);
            }
            else {
                $scope.wait.push({ "hostel": $scope.hostelW, "type": $scope.typeW, "floor": $scope.floorW, "seater": $scope.seaterW, "price": d.data, "flag": 0 });
                $scope.amtW = Math.max.apply(Math, $scope.wait.map(function (item) { return item.price; }));
                $scope.hostelW = undefined;
                $scope.typeW = undefined;
                $scope.floorW = undefined;
                $scope.seaterW = undefined;

            }
        }, function error(d) {
            console.log("Error in HostelBooking -> booknowClk Function");
        });

    }
    $scope.deleteW = function (indx) {
        $scope.wait.splice(indx, 1);
    }
    $scope.paywait = function () {
        if (confirm("Are You Sure To Pay ?")) {
            var Path = "/Hostel/PayWaitHostel";
            var noP = $scope.wait;
            var feeSp = myService.UserLogin(noP, Path);
            feeSp.then(function success(d) {
                if (d.data.toString().indexOf('Ok:') != -1) {
                    openMyPayPopUp(d.data.toString().replace("Ok:", ""), 0, 0);
                    $("#close2").click();
                    window.location = "/FeeSubmit/RedirectRequest";
                }
                else {
                    alert(d.data);
                }
            }, function error(d) {
                console.log("Error in HostelBooking -> paywait Function");
            });
        }
    }
});

var code;
function createCaptcha() {
    //clear the contents of captcha div first 
    document.getElementById('captcha').innerHTML = "";
    var charsArray = "01234ABCDEFGHIJKL56789MNOPQRSTUabcdefghVWXYZkmnpqrtu";
    var lengthOtp = 5;
    var captcha = [];
    for (var i = 0; i < lengthOtp; i++) {
        //below code will not allow Repetition of Characters
        var index = Math.floor(Math.random() * charsArray.length + 1); //get the next character from the array
        if (captcha.indexOf(charsArray[index]) == -1)
            captcha.push(charsArray[index]);
        else i--;
    }
    var canv = document.createElement("canvas");
    canv.id = "captcha";
    canv.width = 100;
    canv.height = 50;
    var ctx = canv.getContext("2d");
    ctx.font = "25px Georgia";
    ctx.strokeText(captcha.join(""), 0, 30);
    code = captcha.join("");
    document.getElementById("captcha").appendChild(canv);
}
function validateCaptcha() {
    event.preventDefault();
    if (document.getElementById("cpatchaTextBox").value == code) {
        return "success"
    } else {
        return "fail";
    }
}
