using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace DaBo.ConfigHandlerDemo
{
    /// <summary>
    /// Contrived example class that we'll be populating from 
    /// the application's configuration file.
    /// </summary>
    class DataLayer
    {
        private string _layerName;
        private List<string> _fieldNames;
        private DataLayerSourceEnum _source;

        /// <summary>
        /// Simple constructor
        /// </summary>
        public DataLayer()
        {
            _fieldNames = new List<string>();
        }

        /// <summary>
        /// Overloaded constructor that takes a node from the 
        /// Config file and populates the object
        /// </summary>
        /// <param name="node"></param>
        public DataLayer(XmlNode node)
        {
            _fieldNames = new List<string>();
            //Pull the layer name from the name assribute of the node
            _layerName = node.Attributes["name"].Value;
            //Parse the string into the enum
            _source = (DataLayerSourceEnum)Enum.Parse(typeof(DataLayerSourceEnum), node.Attributes["source"].Value, true);
            //Handle the fields
            foreach (XmlNode n in node.SelectNodes("//field"))
            {
                //make sure this Field is a child of the current layer node
                if (n.ParentNode == node)
                {
                    _fieldNames.Add(n.Attributes["name"].Value);                   
                }
            }
        }

        #region Properies


        /// <summary>
        /// Name of the layer
        /// </summary>
        public string LayerName
        {
            get
            {
                return _layerName;
            }
            set
            {
                _layerName = value;
            }
        }

        /// <summary>
        /// Source of the layer
        /// </summary>
        public DataLayerSourceEnum Source
        {
            get
            {
                return _source;
            }
            set
            {
                _source = value;
            }
        }

        /// <summary>
        /// Fields in the layer that we need for something.
        /// You'd likely use a class here, but this is an example
        /// so I'm keeping it simple
        /// </summary>
        public List<string> FieldNames
        {
            get
            {
                return _fieldNames;
            }
            set
            {
                _fieldNames = value;
            }
        }
        #endregion
    }
}
