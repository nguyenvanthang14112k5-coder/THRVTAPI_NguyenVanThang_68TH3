using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;
namespace TestRevit2
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_StructuralFraming);

            IList<Element> wallList = collector.WherePasses(filter).WhereElementIsNotElementType().ToElements();

            StringBuilder sb = new StringBuilder();
            foreach (Element wall in wallList) //for each wall
            {
                sb.AppendLine(wall.Name + "::" + wall.Id);
                foreach (Parameter para in wall.Parameters) //for each parameter
                {
                    sb.Append(this.getParameterInfomation(para, doc, ":")); //print parameter information
                    sb.AppendLine();
                }
                sb.AppendLine();
            }
            MessageBox.Show(sb.ToString());
            return Result.Succeeded;
        }

        private string getParameterInfomation(Parameter para, Document doc, string seperator)
        {
            string defName = para.Definition.Name;
            switch (para.StorageType)
            {
                case StorageType.Double: //if the parameter is a double, use AsValueString() to return the value
                    return defName + seperator + para.AsValueString();
                case StorageType.ElementId:
                    //if the parameter is a element id, its Value would be either a positive integer or -1
                    //-1 means an invalid element id
                    ElementId id = para.AsElementId();
                    if (id.Value >= 0) //if Value is not -1, we can get the parameter by Element.Name
                        return defName + seperator + doc.GetElement(id).Name;
                    else //if Value is -1, print -1 because it is an invalid ElementId
                        return defName + seperator + id.Value.ToString();
                case StorageType.String: //if it is a string, we can return it by AsString()
                    return defName + seperator + para.AsString();
                default:
                    return "unknown parameter";
            }
        }
    }
}