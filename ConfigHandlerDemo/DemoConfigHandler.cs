using System;
using System.Xml;
using System.Configuration;
using System.Collections.Generic;


namespace DaBo.ConfigHandlerDemo
{
    /// <summary>
    /// This class implements IConfigurationSectionHandler and allows
    /// us to parse the "plugin" XML nodes found inside App.Config
    /// and return a List of DataLayers objects
    /// </summary>
    public class DataLayerSectionHandler : IConfigurationSectionHandler
    {
        /// <summary>
        /// Constructor that does nothing...
        /// </summary>
        public DataLayerSectionHandler()
        {
        }

        #region IConfigurationSectionHandler Members

        /// <summary>
        /// Iterate through all the child nodes
        ///	of the XMLNode that was passed in (by the section handler plumbin in .NET) 
        /// and extract the information into a list of DataLayer objects
        ///	</summary>
        /// <param name="parent"></param>
        /// <param name="configContext"></param>
        /// <param name="section">The XML section we will iterate against</param>
        /// <returns></returns>
        public object Create(object parent, object configContext, System.Xml.XmlNode section)
        {
            //Initialize the list of datalayers
            List<DataLayer> layers = new List<DataLayer>();            
            //Select the layer nodes
            foreach (XmlNode n in section.SelectNodes("//layer"))
            {
                DataLayer dl = new DataLayer(n);
                layers.Add(dl);
            }           
            return layers;
        }

        #endregion
    }

}

