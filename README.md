# PlanSum2Plan
A Varian ESAPI script that can be used to convert PlanSum into a more normal Verification plan. This comes in handy when two or more plans are coming from different CT images and are summed via registration onto a common image. The verification plan can be used, for example, as base dose plan in optimization.

![image](Image1.png)

## Setup

To use the script, you must compile it on your system. You should be able to open the project with Visual Studio 2019 Community Edition. Open the .sln file. 
The script was developed for Eclipse version 15.6, but it also works on version 18.1. It may not work with further versions of Eclipse or Varian ESAPI.

1. Add Varian dlls for your current version.
2. Compile as Release for x64. For ESAPI 15.6 use .NET Framework version 4.5, for ESAPI 18.1 use .NET Framework 4.8.

## How to use the script

Make sure at least one PlanSum is present in the context tree. Run the script. Select the PlanSum you would like to convert. Type in a new name for the plan, number of fractions and dose per fraction and click OK. The dose per fraction and number of fractions should not influence the final dose values. If the conversion was successful, a short comparison of the dose matrices will be shown.


## Log

1. (01/03/2025) Added the option of defining number of fractions and dose per fraction of the resulting verification plan.
2. (01/01/2027) Changed how the combobox is displayed. In newer versions of Eclipse and ESAPI (~ 18.0) an error caused the dose matrix to be displaced from the correct position. See: https://www.reddit.com/r/esapi/comments/186ccxy/generating_verificationplan_dose_distributions/ . This has been remedied by making an intermediate temporary plan, copying the dose matrix to that plan, and finally copying the temporary plan into the final plan. The temporary plan is deleted at the end.

## Important note

**Before using this program see the [licence](https://github.com/brjdenis/VarianESAPI_PlanSum2Plan/blob/master/LICENSE) and make sure you understand it. The program comes with absolutely no guarantees of any kind.**

```
THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```


## LICENSE

Published under the MIT license. 