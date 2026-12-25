using System.Net;

namespace GymManagementSystemOnline.Templates
{
    public class ResetPasswordTemplate
    {
        public static string ResetPassword(string username,string resetLink)
        {

            var name = WebUtility.HtmlEncode(username);  //<>  < >  : &
            return $"""

                   <div style="background:#f5f7fb;padding:32px 0;font-family:Segoe UI,Arial,sans-serif">
                      <div
                          style="max-width:520px;margin:auto;background:#ffffff;border:1px solid #e3e8f0;border-radius:14px;overflow:hidden">
                          <div
                              style="background:#132849;padding:22px 28px;color:#ffffff;font-size:20px;font-weight:800;letter-spacing:.08em">
                              ROUTE <span style="font-weight:500;letter-spacing:0;color:#b7c5df;font-size:14px">Gym Management</span>
                          </div>
                          <div style="padding:28px">
                              <h2 style="margin:0 0 10px;color:#1e3a6b;font-size:22px">Reset your password</h2>
                              <p style="color:#3a4660;line-height:1.6;margin:0 0 22px">Hi {name}, we got a request to reset the password
                                  of your staff account. Click the button below to choose a new one.</p>
                              <a href="{resetLink}"
                                  style="display:inline-block;background:#1e3a6b;color:#ffffff;text-decoration:none;font-weight:700;padding:12px 22px;border-radius:10px">Reset
                                  password</a>
                              <p style="color:#68748c;font-size:13px;line-height:1.6;margin:22px 0 0">This link works one time and expires
                                  in 2 hours. If you didn't ask for it, you can ignore this email.</p>
                          </div>
                      </div>
                  </div>

                  """;
        }
    }
}
