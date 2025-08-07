app.controller("feeController", function ($scope, myService) {
    $scope.dd_feetype = "";
    $scope.feeMode = [];
    $scope.category = [];
    $scope.feeData = [];
    $scope.feeStucture = [];
    $scope.feeHistory = [];
    $scope.feeDetails = [];
    $scope.otherDues = [];
    $scope.feeTypeArr = [];
    $scope.updateSum = function () {
        //$scope.txt_total = parseInt($scope.txt_feeammount) + parseInt($scope.prevammount) + parseInt($scope.txt_security) + parseInt($scope.txt_alumni) + parseInt($scope.txt_summer) + parseInt($scope.txt_mic) + parseInt($scope.txt_other) + parseInt($scope.txt_reg);
        $scope.txt_total = parseInt($scope.txt_feeammount)  + parseInt($scope.txt_security) + parseInt($scope.txt_alumni) + parseInt($scope.txt_summer) + parseInt($scope.txt_mic) + parseInt($scope.txt_other) + parseInt($scope.txt_reg);
    },
    $scope.clearMe = function (i) {
        $scope.txt_feeammount = 0;
        $scope.prevammount = 0;
        $scope.txt_security = "0";
        $scope.txt_alumni = "0";
        $scope.txt_summer = "0";
        $scope.txt_mic = "0";
        $scope.txt_other = "0";
        $scope.txt_reg = "0";
        if (i == "1") {
            $scope.txt_session = "";
            $scope.dd_feemode = "";
            //$scope.category = [];
        }
        if (i == "2") {
            //$scope.category = [];
        }
        $scope.updateSum(); 
    },
    $scope.LoadBasic = function () {
        var feeType = {};
        var Path = "/FeeSubmit/LoadBasicData";
        var getData3 = myService.UserLogin(feeType, Path);
        getData3.then(function success(d) {
            $scope.feeTypeArr = d.data;
           
        }, function error(d) {
            console.log("Error in FeeSubmit -> LoadBasic Function");
        });
    }
    $scope.LoadBasic();
    $scope.dd_feetypeChange = function () {

        $scope.clearMe("1");
        $scope.category = [];
        if ($scope.dd_feetype != "") {
            var feeType = {
                Username: $scope.dd_feetype
            };
            var Path = "/FeeSubmit/FeeTypeChange";
            var getData2 = myService.UserLogin(feeType, Path);
            getData2.then(function success(d)
            {
               
                if (d.data.reMsg == "") {
                    $scope.feeMode = d.data.list;
                    $scope.txt_session = d.data.sess2;
                    if ($scope.dd_feetype != "Academic") {
                        $scope.dd_feemode = "Full Payment";
                    }
                    if (d.data.list.length == 1) {
                        $scope.feeModeChange();
                    }
                    else {
                        if (d.data.list.length == 2 && d.data.list[0] == '' && d.data.list[1] != '') {
                            $scope.dd_feemode = d.data.list[1];
                            $scope.feeModeChange();
                        }
                    }
                    $scope.feeammount = false;
                }
                else {
                    $scope.feeammount = true;
                    $scope.dd_feetype = "";
                    $scope.category = [];
                    if (d.data.reMsg == undefined)
                    {
                        window.location = "/Main/Index";
                    } else
                    {
                        alert(d.data.reMsg);
                    }
                }
            }, function error(d) {
                console.log("Error in FeeSubmit -> dd_feetypeChange Function");
            });
        }

    },

    $scope.feeModeChange = function () {
        $scope.clearMe("2");
        if ($scope.dd_feemode != "") {
            var feeType = {
                Username: $scope.dd_feemode,
                LoginType: $scope.dd_feetype
            };
            var Path = "/FeeSubmit/FeeModeChange";
            var getData3 = myService.UserLogin(feeType, Path);
            getData3.then(function success(d) {
                $scope.category = d.data.list;
                $scope.feeData = d.data.flist;
                console.log($scope.feeData.length);
                if ($scope.feeData.length > 0) {
                    if ($scope.feeData[0].Message != "Error") {
                        alert($scope.feeData[0].Message);
                    } else {
                        if (d.data.list.length == 2) {
                            $scope.dd_category = d.data.list[1].Text;
                            $scope.CatChange();
                        }
                    }
                }
                }, function error(d) {
                    console.log("Error in FeeSubmit -> dd_feeModeChange Function");
                });
            
        }
    },

    $scope.CatChange = function () {
        $scope.clearMe("9");
        //alert($scope.dd_category);
        var feeType2 = {
            Username: $scope.dd_category,
            Password: $scope.dd_feetype,
            LoginType: $scope.dd_feemode
        };
        //alert($scope.dd_category);
        if ($scope.dd_category != "" && $scope.dd_category != null) {
            var Path = "/FeeSubmit/CategoryChange";
            var getData4 = myService.UserLogin(feeType2, Path);
            getData4.then(function success(d) {
                $scope.feeData = d.data.flist;
                

                $scope.txt_feeammount = parseInt($scope.feeData[0].FeeAmmount);
                $scope.prevammount = parseInt($scope.feeData[0].PrevBal);
                $scope.txt_security = $scope.feeData[0].Security;
                $scope.txt_alumni = $scope.feeData[0].AlumniFee;
                $scope.txt_summer = $scope.feeData[0].ExamSummer;
                $scope.txt_mic = $scope.feeData[0].Misc;
                $scope.txt_other = $scope.feeData[0].AnyOther;
                $scope.txt_reg = $scope.feeData[0].Fine;
                if (parseInt($scope.txt_feeammount) < 20000) {
                    $("#txt_feeammount").attr("disabled", "disabled");
                } else {
                    $("#txt_feeammount").removeAttr("disabled");
                }
                $scope.updateSum();
            }, function error(d) {
                console.log("Error in FeeSubmit -> CatChange Function");
            });

        }
    },

    $scope.paynow = function () {
        if (parseInt($scope.txt_total) < 10) {
            alert('Sorry! Amount Is Less Than 10 Rupees. Please Clear It From Concern Department.');
            return false;
        } else if ((parseInt($scope.txt_total) < parseInt($scope.feeData[0].MinAmount))) {
            alert('Sorry! You Have To Atleast Pay ' + $scope.feeData[0].MinAmount + ' Rs/- As Minimum Amount');
            return false;
        } else {
            var fee = {
                FeeType: $scope.dd_feetype,
                FeeSession: $scope.txt_session,
                FeeMode: $scope.dd_feemode,
                // Paymode:$scope.dd_feetype,
                Category: $scope.dd_category,
                FeeAmmount: $scope.txt_feeammount,
                PrevBal: $scope.prevammount,
                Security: $scope.txt_security,
                AlumniFee: $scope.txt_alumni,
                ExamSummer: $scope.txt_summer,
                Misc: $scope.txt_mic,
                AnyOther: $scope.txt_other,
                Fine: $scope.txt_reg,
                TotalAmount: $scope.txt_total,
                MinAmount: $scope.feeData[0].MinAmount
            };
            var Path = "/FeeSubmit/PayNow";
            var getData = myService.UserLogin(fee, Path);
            getData.then(function success(d) {
                if (d.data.toString().indexOf("Ok:") != -1) {
                    openMyPayPopUp(d.data.toString().replace("Ok:", ""), 0, 0);

                    $scope.txt_feeammount = 0;
                    $scope.prevammount = 0;
                    $scope.txt_security = "0";
                    $scope.txt_alumni = "0";
                    $scope.txt_summer = "0";
                    $scope.txt_mic = "0";
                    $scope.txt_other = "0";
                    $scope.txt_reg = "0";
                    $scope.dd_feetype = "";
                    $scope.txt_session = "";
                    $scope.dd_feemode = "";
                    $scope.dd_category = "";
                    $scope.txt_total = 0;
                    $scope.dd_category = "";
                    $scope.category = [];
                }
                else {
                    swal("Alert", d.data);
                }
            }, function error(d) {
                console.log("Error in FeeSubmit -> paynow Function");
            });
        }
    },

   $scope.feeStustureFn = function () {
       var Path = "/FeeSubmit/FeeStructureAndStatus";
       var noP = "";
       var feeSt = myService.UserLogin(noP, Path);
       feeSt.then(function success(d) {
           $scope.feeStucture = d.data.sList;
           $scope.otherDues = d.data.oList;
       }, function error(d) {
           console.log("Error in FeeSubmit -> feeStustureFn Function");
       });
   },
    $("#tab-2").click(function () {
        $scope.feeStustureFn();
    }),
    $scope.feeHistoryFn = function () {
        $scope.feeHistory = [];
        var Path = "/FeeSubmit/TransactionHistory";
        var noP = "";
        var feeSt = myService.UserLogin(noP, Path);
        feeSt.then(function success(d) {
            $scope.feeHistory = d.data;
        }, function error(d) {
            console.log("Error in FeeSubmit -> feeHistoryFn Function");
        });
    },
    $("#tab-3").click(function () {
        
        $scope.feeHistoryFn();
    }),
    $scope.DetailsFn = function () {
        var Path = "/FeeSubmit/FeeDetails";
        var noP = "";
        var feeD = myService.UserLogin(noP, Path);
        feeD.then(function success(d) {
            $scope.feeDetails = d.data;
        }, function error(d) {
            console.log("Error in FeeSubmit -> DetailsFn Function");
        });
    },
     $("#tab-0").click(function () {
         $scope.DetailsFn();
     }),
     $scope.feeStustureFn();
    $scope.PrintTR = function (ref) {
        openMyPayPopUp("https://glauniversity.in/Payment/Response.aspx?RefID=" + ref, 0, 0);
    };
});