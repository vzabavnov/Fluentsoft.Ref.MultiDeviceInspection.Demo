// © 2026 Fluent Software Corporation. All rights reserved.
// Author: Vadim Zabavnov (vzabavnov@fluentsoft.net)
// 
// This file is part of the Fluentsoft.Ref.MultiDeviceInspection.Demo.
// The demo source code is provided for evaluation and demonstration purposes.
// It depends on Fluentsoft demo packages and signed demo license files.
// Production use of Fluentsoft demo packages is not permitted.
// See LICENSE.txt for details.

using Fluentsoft.Ref.MultiDeviceInspection.Demo;

try
{
    MultiDeviceInspectionDemo.Run();

    return 0;
}
catch (FluentsoftRefDemoLicenseException exception)
{
    Console.Error.WriteLine(exception.Message);

    return 2;
}
catch (FluentsoftRefMatrixDemoLicenseException exception)
{
    Console.Error.WriteLine(exception.Message);

    return 3;
}
