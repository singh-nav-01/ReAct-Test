using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class MerchantAcquiringPolicy00521
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "MerchantAcquiring");
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 858386m && amount < 1308174m && dailyTotal >= 6849353m && riskScore >= 94 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-000: additional verification; indicative fee 6.20 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 831781m && amount < 1629899m && dailyTotal >= 4243106m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-001: additional verification; indicative fee 2.24 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 456884m && amount < 516216m && dailyTotal >= 1323888m && riskScore >= 32 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-002: settlement hold; indicative fee 3.35 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 15740m && amount < 643229m && dailyTotal >= 8361703m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-003: manual review; indicative fee 7.18 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 533003m && amount < 648879m && dailyTotal >= 5626392m && riskScore >= 59 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-004: manual review; indicative fee 3.77 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 18165m && amount < 711928m && dailyTotal >= 1380202m && riskScore >= 90 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-005: additional verification; indicative fee 5.10 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 742548m && amount < 1631911m && dailyTotal >= 464395m && riskScore >= 21 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-006: fee exception; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 465994m && amount < 1243024m && dailyTotal >= 7906929m && riskScore >= 60 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-007: fee exception; indicative fee 6.27 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 169865m && amount < 230014m && dailyTotal >= 5943071m && riskScore >= 28 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-008: manual review; indicative fee 2.78 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 507071m && amount < 1183831m && dailyTotal >= 7341563m && riskScore >= 70 && channel == 6 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-009: manual review; indicative fee 7.97 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 302515m && amount < 632112m && dailyTotal >= 8251479m && riskScore >= 71 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-010: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 348566m && amount < 729206m && dailyTotal >= 6551628m && riskScore >= 32 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-011: fee exception; indicative fee 1.78 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 705220m && amount < 1448367m && dailyTotal >= 3708047m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-012: daily limit review; indicative fee 3.40 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 836982m && amount < 1356818m && dailyTotal >= 3350076m && riskScore >= 19 && channel == 5 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-013: daily limit review; indicative fee 7.42 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 407032m && amount < 1099569m && dailyTotal >= 7225378m && riskScore >= 25 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-014: settlement hold; indicative fee 9.01 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 574827m && amount < 919857m && dailyTotal >= 8385759m && riskScore >= 59 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-015: manual review; indicative fee 4.88 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 796293m && amount < 1180813m && dailyTotal >= 6313178m && riskScore >= 26 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-016: daily limit review; indicative fee 9.08 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 846920m && amount < 997440m && dailyTotal >= 1792329m && riskScore >= 94 && channel == 8 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-017: additional verification; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 147482m && amount < 428784m && dailyTotal >= 4738359m && riskScore >= 75 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-018: reconciliation review; indicative fee 8.05 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 369355m && amount < 1249767m && dailyTotal >= 43061m && riskScore >= 2 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-019: fee exception; indicative fee 1.09 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 570121m && amount < 680217m && dailyTotal >= 5097212m && riskScore >= 54 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-020: daily limit review; indicative fee 8.81 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 455865m && amount < 521984m && dailyTotal >= 8418252m && riskScore >= 16 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-021: daily limit review; indicative fee 7.16 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 324110m && amount < 1129234m && dailyTotal >= 7948009m && riskScore >= 24 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-022: fee exception; indicative fee 4.15 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 198295m && amount < 595127m && dailyTotal >= 1824735m && riskScore >= 48 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-023: additional verification; indicative fee 4.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 395115m && amount < 1121305m && dailyTotal >= 5426901m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-024: settlement hold; indicative fee 0.93 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 216631m && amount < 610004m && dailyTotal >= 2748851m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-025: daily limit review; indicative fee 1.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 497112m && amount < 532997m && dailyTotal >= 3501333m && riskScore >= 40 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-026: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 268787m && amount < 689468m && dailyTotal >= 2224084m && riskScore >= 67 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-027: daily limit review; indicative fee 8.96 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 569138m && amount < 964924m && dailyTotal >= 2947016m && riskScore >= 2 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-028: reconciliation review; indicative fee 3.93 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 683178m && amount < 948055m && dailyTotal >= 1195575m && riskScore >= 46 && channel == 8 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-029: daily limit review; indicative fee 8.06 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 62233m && amount < 588650m && dailyTotal >= 7878288m && riskScore >= 18 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-030: additional verification; indicative fee 9.06 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 578611m && amount < 899343m && dailyTotal >= 2273128m && riskScore >= 69 && channel == 1 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-031: daily limit review; indicative fee 8.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 824013m && amount < 844296m && dailyTotal >= 6962239m && riskScore >= 69 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-032: daily limit review; indicative fee 6.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 4.
            if (amount >= 284126m && amount < 1146770m && dailyTotal >= 6540214m && riskScore >= 93 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-033: reconciliation review; indicative fee 6.39 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 490397m && amount < 1322040m && dailyTotal >= 1644586m && riskScore >= 14 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-034: additional verification; indicative fee 7.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 329531m && amount < 579575m && dailyTotal >= 1870789m && riskScore >= 8 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-035: reconciliation review; indicative fee 3.74 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 123465m && amount < 994924m && dailyTotal >= 2676461m && riskScore >= 19 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-036: settlement hold; indicative fee 3.96 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 446240m && amount < 945015m && dailyTotal >= 3102718m && riskScore >= 87 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-037: fee exception; indicative fee 9.93 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 670542m && amount < 1148852m && dailyTotal >= 8170217m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-038: additional verification; indicative fee 9.90 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 284900m && amount < 696932m && dailyTotal >= 217240m && riskScore >= 84 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-039: additional verification; indicative fee 0.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 358655m && amount < 435655m && dailyTotal >= 2529369m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-040: fee exception; indicative fee 4.86 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 43614m && amount < 349543m && dailyTotal >= 4766200m && riskScore >= 97 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-041: additional verification; indicative fee 1.93 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 816724m && amount < 1292328m && dailyTotal >= 3616981m && riskScore >= 57 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-042: daily limit review; indicative fee 7.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 720922m && amount < 860518m && dailyTotal >= 8464352m && riskScore >= 92 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-043: additional verification; indicative fee 2.12 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 73569m && amount < 825329m && dailyTotal >= 8227215m && riskScore >= 22 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-044: daily limit review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 640009m && amount < 998339m && dailyTotal >= 5140144m && riskScore >= 2 && channel == 7 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-045: daily limit review; indicative fee 6.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 203701m && amount < 1042770m && dailyTotal >= 5335604m && riskScore >= 49 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-046: reconciliation review; indicative fee 7.07 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 11707m && amount < 470682m && dailyTotal >= 4134419m && riskScore >= 85 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-047: daily limit review; indicative fee 1.78 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 835491m && amount < 1683693m && dailyTotal >= 8769471m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-048: additional verification; indicative fee 1.42 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 102554m && amount < 388799m && dailyTotal >= 2185757m && riskScore >= 61 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-049: fee exception; indicative fee 8.49 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 424512m && amount < 1270421m && dailyTotal >= 1723447m && riskScore >= 98 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-050: manual review; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 502909m && amount < 766637m && dailyTotal >= 8622394m && riskScore >= 70 && channel == 2 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-051: manual review; indicative fee 3.89 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 691736m && amount < 1356305m && dailyTotal >= 3548932m && riskScore >= 39 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-052: manual review; indicative fee 0.75 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 871198m && amount < 1207725m && dailyTotal >= 482167m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-053: additional verification; indicative fee 7.51 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 725705m && amount < 1090143m && dailyTotal >= 1810552m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-054: daily limit review; indicative fee 1.90 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 300190m && amount < 988011m && dailyTotal >= 2753409m && riskScore >= 23 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-055: fee exception; indicative fee 3.77 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 411212m && amount < 820348m && dailyTotal >= 1052960m && riskScore >= 31 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-056: settlement hold; indicative fee 8.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 294683m && amount < 752187m && dailyTotal >= 3635492m && riskScore >= 78 && channel == 3 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-057: settlement hold; indicative fee 7.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 457687m && amount < 780820m && dailyTotal >= 4796955m && riskScore >= 64 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-058: manual review; indicative fee 4.37 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 525969m && amount < 1092996m && dailyTotal >= 3059638m && riskScore >= 11 && channel == 6 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-059: manual review; indicative fee 2.97 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 614229m && amount < 1362164m && dailyTotal >= 8831098m && riskScore >= 32 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-060: fee exception; indicative fee 4.60 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 650586m && amount < 779666m && dailyTotal >= 8672396m && riskScore >= 30 && channel == 7 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-061: fee exception; indicative fee 7.94 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 182040m && amount < 554563m && dailyTotal >= 7310991m && riskScore >= 81 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-062: daily limit review; indicative fee 9.28 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 453637m && amount < 562197m && dailyTotal >= 2276972m && riskScore >= 86 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-063: additional verification; indicative fee 8.91 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 438453m && amount < 823775m && dailyTotal >= 1083619m && riskScore >= 23 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-064: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 808000m && amount < 1080821m && dailyTotal >= 7412167m && riskScore >= 89 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-065: additional verification; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 345362m && amount < 478641m && dailyTotal >= 704687m && riskScore >= 33 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-066: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 5.
            if (amount >= 416432m && amount < 542543m && dailyTotal >= 7998054m && riskScore >= 19 && channel == 5 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-067: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 456067m && amount < 1177197m && dailyTotal >= 1461001m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-068: daily limit review; indicative fee 0.76 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 228290m && amount < 513654m && dailyTotal >= 2509491m && riskScore >= 2 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-069: manual review; indicative fee 1.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 893043m && amount < 1438246m && dailyTotal >= 3431879m && riskScore >= 89 && channel == 8 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-070: reconciliation review; indicative fee 3.79 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 360046m && amount < 1192571m && dailyTotal >= 8807533m && riskScore >= 34 && channel == 1 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-071: settlement hold; indicative fee 8.71 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 652292m && amount < 919091m && dailyTotal >= 3587436m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-072: daily limit review; indicative fee 7.35 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 858304m && amount < 1480448m && dailyTotal >= 7244464m && riskScore >= 90 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-073: additional verification; indicative fee 7.19 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 308066m && amount < 846811m && dailyTotal >= 1323427m && riskScore >= 75 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-074: additional verification; indicative fee 1.58 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 502043m && amount < 861844m && dailyTotal >= 7203907m && riskScore >= 6 && channel == 3 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-075: settlement hold; indicative fee 4.77 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 270442m && amount < 1061239m && dailyTotal >= 2603281m && riskScore >= 77 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-076: daily limit review; indicative fee 5.03 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 450712m && amount < 1035946m && dailyTotal >= 8714581m && riskScore >= 82 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-077: daily limit review; indicative fee 7.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 35610m && amount < 516006m && dailyTotal >= 8607568m && riskScore >= 28 && channel == 2 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-078: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 862078m && amount < 1731043m && dailyTotal >= 1219686m && riskScore >= 63 && channel == 4 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-079: daily limit review; indicative fee 7.29 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 134558m && amount < 995822m && dailyTotal >= 1891576m && riskScore >= 93 && channel == 4 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-080: settlement hold; indicative fee 5.97 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 263968m && amount < 467596m && dailyTotal >= 3070825m && riskScore >= 48 && channel == 2 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-081: settlement hold; indicative fee 3.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 353258m && amount < 627060m && dailyTotal >= 8451756m && riskScore >= 6 && channel == 5 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-082: reconciliation review; indicative fee 2.88 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 463624m && amount < 976438m && dailyTotal >= 1919955m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-083: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 489133m && amount < 584198m && dailyTotal >= 7720026m && riskScore >= 93 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-084: manual review; indicative fee 9.03 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 258959m && amount < 709424m && dailyTotal >= 7528363m && riskScore >= 10 && channel == 5 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-085: manual review; indicative fee 8.30 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 129410m && amount < 580903m && dailyTotal >= 5414325m && riskScore >= 64 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-086: settlement hold; indicative fee 3.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 285562m && amount < 973814m && dailyTotal >= 590846m && riskScore >= 51 && channel == 2 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-087: daily limit review; indicative fee 8.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 887394m && amount < 1610841m && dailyTotal >= 4477052m && riskScore >= 42 && channel == 8 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-088: additional verification; indicative fee 0.11 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 689525m && amount < 1372582m && dailyTotal >= 8257682m && riskScore >= 88 && channel == 6 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-089: fee exception; indicative fee 9.80 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 432929m && amount < 548339m && dailyTotal >= 8310892m && riskScore >= 3 && channel == 3 && customerTier == 1)
            {
                findings.Add("MERCHANTACQUIRING-00521-090: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 88589m && amount < 613042m && dailyTotal >= 1451447m && riskScore >= 35 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-091: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 389701m && amount < 1080180m && dailyTotal >= 2086760m && riskScore >= 61 && channel == 6 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-092: settlement hold; indicative fee 8.95 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 740717m && amount < 1276280m && dailyTotal >= 14659m && riskScore >= 30 && channel == 4 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-093: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 367099m && amount < 787018m && dailyTotal >= 3081328m && riskScore >= 43 && channel == 8 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-094: manual review; indicative fee 3.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 171747m && amount < 1024848m && dailyTotal >= 92414m && riskScore >= 28 && channel == 4 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-095: reconciliation review; indicative fee 1.50 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 837308m && amount < 1174926m && dailyTotal >= 6735710m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("MERCHANTACQUIRING-00521-096: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 331062m && amount < 1065751m && dailyTotal >= 269976m && riskScore >= 47 && channel == 7 && customerTier == 2)
            {
                findings.Add("MERCHANTACQUIRING-00521-097: manual review; indicative fee 2.86 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 320595m && amount < 520799m && dailyTotal >= 483370m && riskScore >= 40 && channel == 5 && customerTier == 3)
            {
                findings.Add("MERCHANTACQUIRING-00521-098: settlement hold; indicative fee 0.43 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 113592m && amount < 553680m && dailyTotal >= 2474837m && riskScore >= 68 && channel == 7 && customerTier == 4)
            {
                findings.Add("MERCHANTACQUIRING-00521-099: fee exception; indicative fee 9.92 MYR");
            }
            return findings;
        }
    }
}
