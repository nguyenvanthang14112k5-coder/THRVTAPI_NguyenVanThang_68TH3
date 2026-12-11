using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ThucHanhRevitAPI
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        private readonly List<string> paramNames = new List<string>
        {
            "ElementID",
            "Position_X1",
            "Position_Y1",
            "Position_Z1",
            "Position_X2",
            "Position_Y2",
            "Position_Z2"
        };

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            Transaction trans = new Transaction(doc);
            trans.Start("Add Wall Parameters and Values");

            string sharedParamPath = "C:\\RevitAPI\\ShareParameter.txt";
            FileStream fileStream = File.Create(sharedParamPath);
            fileStream.Close();

            doc.Application.SharedParametersFilename = sharedParamPath;
            DefinitionFile defFile = doc.Application.OpenSharedParameterFile();

            bool bindResult = SetNewParametersToWall(uidoc.Application, defFile, paramNames);

            if (bindResult)
            {
                doc.Regenerate();
                PopulateWallData(doc);
                MessageBox.Show("Đã tạo thành công 7 trường dữ liệu Text và cập nhật thông tin cho tất cả Wall!");
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra hoặc tham số đã tồn tại!");
            }

            trans.Commit();
            return Result.Succeeded;
        }

        public bool SetNewParametersToWall(UIApplication app, DefinitionFile myDefinitionFile, List<string> parameterNames)
        {
            DefinitionGroups myGroups = myDefinitionFile.Groups;
            DefinitionGroup myGroup = myGroups.Create("Revit API Course");

            CategorySet myCategories = app.Application.Create.NewCategorySet();
            Category myCategory = Category.GetCategory(app.ActiveUIDocument.Document, BuiltInCategory.OST_Walls);
            myCategories.Insert(myCategory);

            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);
            BindingMap bindingMap = app.ActiveUIDocument.Document.ParameterBindings;

            bool allSuccess = true;

            foreach (string paramName in parameterNames)
            {
                ExternalDefinitionCreationOptions option = new ExternalDefinitionCreationOptions(paramName, SpecTypeId.String.Text);
                Definition myDefinition = myGroup.Definitions.Create(option);

                bool bindOK = bindingMap.Insert(myDefinition, instanceBinding, GroupTypeId.Text);
                if (!bindOK)
                {
                    allSuccess = false;
                }
            }

            return allSuccess;
        }

        private void PopulateWallData(Document doc)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            IList<Element> walls = collector.OfClass(typeof(Wall)).ToElements();

            foreach (Element elem in walls)
            {
                Wall wall = elem as Wall;
                if (wall == null) continue;

                SetParameterValue(wall, "ElementID", wall.Id.ToString());

                LocationCurve locCurve = wall.Location as LocationCurve;
                if (locCurve != null && locCurve.Curve != null)
                {
                    XYZ startPoint = locCurve.Curve.GetEndPoint(0);
                    XYZ endPoint = locCurve.Curve.GetEndPoint(1);

                    SetParameterValue(wall, "Position_X1", startPoint.X.ToString());
                    SetParameterValue(wall, "Position_Y1", startPoint.Y.ToString());
                    SetParameterValue(wall, "Position_Z1", startPoint.Z.ToString());

                    SetParameterValue(wall, "Position_X2", endPoint.X.ToString());
                    SetParameterValue(wall, "Position_Y2", endPoint.Y.ToString());
                    SetParameterValue(wall, "Position_Z2", endPoint.Z.ToString());
                }
            }
        }

        private void SetParameterValue(Element elem, string paramName, string value)
        {
            Parameter param = elem.LookupParameter(paramName);
            if (param != null && !param.IsReadOnly)
            {
                param.Set(value);
            }
        }
    }
}