class com.opencpi.util.Reporting
{
   static var output;
   static var DEBUG = true;
   static var DEBUG_FPS = com.opencpi.util.Reporting.DEBUG;
   static var DEBUG_SOUNDS = com.opencpi.util.Reporting.DEBUG;
   static var DEBUG_LOCALE = com.opencpi.util.Reporting.DEBUG;
   static var DEBUG_SECURITY = com.opencpi.util.Reporting.DEBUG;
   static var DEBUGLEVEL_VERBOSE = 0;
   static var DEBUGLEVEL_MESSAGE = 1;
   static var DEBUGLEVEL_WARNING = 2;
   static var DEBUGLEVEL_ERROR = 3;
   static var debugLevel = com.opencpi.util.Reporting.DEBUGLEVEL_MESSAGE;
   function Reporting()
   {
   }
   static function addDebugOutput(debugText)
   {
      if(com.opencpi.util.Reporting.output == undefined)
      {
         com.opencpi.util.Reporting.output = new Array();
      }
      com.opencpi.util.Reporting.output.push(debugText);
   }
   static function setDebugLevel(level)
   {
      if(com.opencpi.util.Reporting.debugLevel > com.opencpi.util.Reporting.DEBUGLEVEL_ERROR || com.opencpi.util.Reporting.debugLevel < com.opencpi.util.Reporting.DEBUGLEVEL_VERBOSE)
      {
         com.opencpi.util.Reporting.debugTrace("(Reporting) incorrect debug level given in setDebugLevel: " + level,com.opencpi.util.Reporting.DEBUGLEVEL_WARNING);
      }
      else
      {
         com.opencpi.util.Reporting.debugLevel = level;
      }
   }
   static function debugTrace(message, priority)
   {
      if(priority == undefined)
      {
         priority = com.opencpi.util.Reporting.DEBUGLEVEL_VERBOSE;
      }
      var _loc1_;
      if(com.opencpi.util.Reporting.DEBUG)
      {
         if(com.opencpi.util.Reporting.debugLevel <= priority)
         {
            switch(priority)
            {
               case com.opencpi.util.Reporting.DEBUGLEVEL_ERROR:
                  _loc1_ = "ERROR! " + message;
                  break;
               case com.opencpi.util.Reporting.DEBUGLEVEL_WARNING:
                  _loc1_ = "WARNING: " + message;
                  break;
               case com.opencpi.util.Reporting.DEBUGLEVEL_MESSAGE:
                  _loc1_ = "MESSAGE: " + message;
                  break;
               case com.opencpi.util.Reporting.DEBUGLEVEL_VERBOSE:
               default:
                  _loc1_ = "VERBOSE: " + message;
            }
            for(var _loc2_ in com.opencpi.util.Reporting.output)
            {
               com.opencpi.util.Reporting.output[_loc2_].text = _loc1_ + "\n" + com.opencpi.util.Reporting.output[_loc2_].text;
            }
         }
      }
   }
}
