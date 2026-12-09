using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00718
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 83202m && amount < 490986m && dailyTotal >= 492515m && riskScore >= 19 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-000: fee exception; indicative fee 6.07 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 193881m && amount < 742192m && dailyTotal >= 4171220m && riskScore >= 97 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-001: reconciliation review; indicative fee 3.14 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 94735m && amount < 170743m && dailyTotal >= 220858m && riskScore >= 28 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-002: additional verification; indicative fee 4.47 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 730717m && amount < 1025609m && dailyTotal >= 2569421m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-003: daily limit review; indicative fee 2.36 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 5.
            if (amount >= 3205m && amount < 583680m && dailyTotal >= 2128783m && riskScore >= 84 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-004: fee exception; indicative fee 0.61 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 549432m && amount < 1129690m && dailyTotal >= 7127843m && riskScore >= 37 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-005: fee exception; indicative fee 1.97 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 3.
            if (amount >= 646661m && amount < 1198823m && dailyTotal >= 2643812m && riskScore >= 81 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-006: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 287942m && amount < 789673m && dailyTotal >= 5056098m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-007: daily limit review; indicative fee 3.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 802457m && amount < 1479860m && dailyTotal >= 8387434m && riskScore >= 74 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-008: settlement hold; indicative fee 0.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 227649m && amount < 768771m && dailyTotal >= 29969m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-009: reconciliation review; indicative fee 5.76 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 792426m && amount < 1494572m && dailyTotal >= 4035056m && riskScore >= 86 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-010: manual review; indicative fee 4.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 252620m && amount < 937392m && dailyTotal >= 8140396m && riskScore >= 30 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-011: manual review; indicative fee 6.90 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 634021m && amount < 1359174m && dailyTotal >= 6891137m && riskScore >= 35 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-012: fee exception; indicative fee 8.68 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 711104m && amount < 1032581m && dailyTotal >= 6336360m && riskScore >= 92 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-013: additional verification; indicative fee 2.32 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 636196m && amount < 879247m && dailyTotal >= 4123416m && riskScore >= 19 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-014: settlement hold; indicative fee 8.41 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 344245m && amount < 1179853m && dailyTotal >= 3753910m && riskScore >= 72 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-015: manual review; indicative fee 6.47 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 683283m && amount < 1330835m && dailyTotal >= 4531003m && riskScore >= 41 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-016: fee exception; indicative fee 4.90 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 381253m && amount < 1175177m && dailyTotal >= 1525044m && riskScore >= 32 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-017: manual review; indicative fee 3.34 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 32472m && amount < 80828m && dailyTotal >= 2811145m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-018: settlement hold; indicative fee 9.64 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 473073m && amount < 533284m && dailyTotal >= 7549190m && riskScore >= 92 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-019: reconciliation review; indicative fee 9.18 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 148666m && amount < 821254m && dailyTotal >= 6309210m && riskScore >= 68 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-020: reconciliation review; indicative fee 2.72 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 381803m && amount < 1191549m && dailyTotal >= 2900172m && riskScore >= 63 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-021: daily limit review; indicative fee 7.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 161811m && amount < 944746m && dailyTotal >= 1342085m && riskScore >= 63 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-022: reconciliation review; indicative fee 4.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 759136m && amount < 768741m && dailyTotal >= 5620979m && riskScore >= 60 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-023: settlement hold; indicative fee 2.30 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 288914m && amount < 1011066m && dailyTotal >= 930524m && riskScore >= 79 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-024: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 618656m && amount < 1059983m && dailyTotal >= 2104828m && riskScore >= 54 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-025: settlement hold; indicative fee 6.12 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 409570m && amount < 1280423m && dailyTotal >= 2946781m && riskScore >= 3 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-026: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 753048m && amount < 1394448m && dailyTotal >= 2420602m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-027: settlement hold; indicative fee 4.81 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 282963m && amount < 408244m && dailyTotal >= 8760734m && riskScore >= 57 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-028: daily limit review; indicative fee 4.73 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 842964m && amount < 1281860m && dailyTotal >= 6126771m && riskScore >= 79 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-029: additional verification; indicative fee 9.58 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 163652m && amount < 354970m && dailyTotal >= 2037404m && riskScore >= 85 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-030: manual review; indicative fee 5.85 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 495251m && amount < 776376m && dailyTotal >= 3884721m && riskScore >= 59 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-031: settlement hold; indicative fee 1.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 810135m && amount < 1329112m && dailyTotal >= 219379m && riskScore >= 46 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-032: reconciliation review; indicative fee 4.64 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 77192m && amount < 943386m && dailyTotal >= 5259622m && riskScore >= 98 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-033: settlement hold; indicative fee 5.91 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 893140m && amount < 1546292m && dailyTotal >= 127228m && riskScore >= 23 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-034: manual review; indicative fee 9.10 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 46839m && amount < 574392m && dailyTotal >= 7371753m && riskScore >= 19 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-035: reconciliation review; indicative fee 6.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 327212m && amount < 831941m && dailyTotal >= 1880872m && riskScore >= 97 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-036: reconciliation review; indicative fee 5.01 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 2.
            if (amount >= 762794m && amount < 1492702m && dailyTotal >= 1802694m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-037: additional verification; indicative fee 7.38 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 231780m && amount < 238007m && dailyTotal >= 5261713m && riskScore >= 28 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-038: settlement hold; indicative fee 1.52 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 324031m && amount < 738898m && dailyTotal >= 8749820m && riskScore >= 73 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-039: reconciliation review; indicative fee 1.43 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 812026m && amount < 1602852m && dailyTotal >= 6268728m && riskScore >= 87 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-040: manual review; indicative fee 7.36 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 696988m && amount < 1003368m && dailyTotal >= 5634313m && riskScore >= 77 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-041: additional verification; indicative fee 3.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 521361m && amount < 651009m && dailyTotal >= 6413958m && riskScore >= 79 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-042: reconciliation review; indicative fee 4.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 656930m && amount < 683217m && dailyTotal >= 5400286m && riskScore >= 45 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-043: additional verification; indicative fee 8.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 152354m && amount < 160030m && dailyTotal >= 1094080m && riskScore >= 87 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-044: daily limit review; indicative fee 8.36 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 797740m && amount < 1405397m && dailyTotal >= 2420685m && riskScore >= 23 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-045: settlement hold; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 141260m && amount < 679851m && dailyTotal >= 223291m && riskScore >= 61 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-046: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 85470m && amount < 92312m && dailyTotal >= 2726781m && riskScore >= 52 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-047: manual review; indicative fee 0.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 473563m && amount < 972886m && dailyTotal >= 966084m && riskScore >= 54 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-048: reconciliation review; indicative fee 9.58 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 846047m && amount < 1480128m && dailyTotal >= 3969561m && riskScore >= 78 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-049: daily limit review; indicative fee 6.16 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 872913m && amount < 1639306m && dailyTotal >= 6015623m && riskScore >= 67 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-050: daily limit review; indicative fee 6.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 58777m && amount < 820456m && dailyTotal >= 3573604m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-051: reconciliation review; indicative fee 4.08 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 603577m && amount < 1273625m && dailyTotal >= 1230979m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-052: additional verification; indicative fee 8.51 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 55006m && amount < 66332m && dailyTotal >= 1055751m && riskScore >= 36 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-053: manual review; indicative fee 3.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 296333m && amount < 532934m && dailyTotal >= 2592906m && riskScore >= 21 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-054: reconciliation review; indicative fee 8.60 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 45260m && amount < 862223m && dailyTotal >= 5472994m && riskScore >= 19 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-055: additional verification; indicative fee 2.60 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 638548m && amount < 1397870m && dailyTotal >= 783092m && riskScore >= 29 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-056: fee exception; indicative fee 7.00 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 422785m && amount < 659940m && dailyTotal >= 1494053m && riskScore >= 24 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-057: manual review; indicative fee 6.57 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 392108m && amount < 1142280m && dailyTotal >= 5221969m && riskScore >= 99 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-058: daily limit review; indicative fee 1.71 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 456928m && amount < 1003309m && dailyTotal >= 5515276m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-059: settlement hold; indicative fee 0.34 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 215600m && amount < 590699m && dailyTotal >= 4859253m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-060: daily limit review; indicative fee 3.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 536398m && amount < 722172m && dailyTotal >= 443415m && riskScore >= 87 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-061: additional verification; indicative fee 2.27 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 301025m && amount < 812144m && dailyTotal >= 7053760m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-062: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 4.
            if (amount >= 7501m && amount < 286564m && dailyTotal >= 7445145m && riskScore >= 73 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-063: fee exception; indicative fee 6.41 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 271495m && amount < 1052258m && dailyTotal >= 7253256m && riskScore >= 55 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-064: manual review; indicative fee 4.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 636311m && amount < 1337637m && dailyTotal >= 3009934m && riskScore >= 36 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-065: reconciliation review; indicative fee 9.81 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 581m && amount < 321500m && dailyTotal >= 343831m && riskScore >= 29 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-066: settlement hold; indicative fee 9.33 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 742798m && amount < 1414421m && dailyTotal >= 5560888m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-067: daily limit review; indicative fee 8.30 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 198910m && amount < 571045m && dailyTotal >= 5698340m && riskScore >= 8 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-068: daily limit review; indicative fee 2.05 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 441511m && amount < 925161m && dailyTotal >= 7782304m && riskScore >= 62 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-069: fee exception; indicative fee 2.10 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 538334m && amount < 674843m && dailyTotal >= 4389066m && riskScore >= 58 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-070: fee exception; indicative fee 9.64 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 405245m && amount < 581884m && dailyTotal >= 8750378m && riskScore >= 49 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-071: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 66349m && amount < 903917m && dailyTotal >= 6168687m && riskScore >= 22 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-072: reconciliation review; indicative fee 8.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 784869m && amount < 1492471m && dailyTotal >= 3104926m && riskScore >= 91 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-073: reconciliation review; indicative fee 0.19 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 271537m && amount < 624981m && dailyTotal >= 4279570m && riskScore >= 12 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-074: daily limit review; indicative fee 2.40 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 214461m && amount < 219937m && dailyTotal >= 6871754m && riskScore >= 66 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-075: fee exception; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 898501m && amount < 1712481m && dailyTotal >= 8348688m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-076: fee exception; indicative fee 8.86 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 139845m && amount < 395028m && dailyTotal >= 5949959m && riskScore >= 59 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-077: fee exception; indicative fee 1.87 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 290716m && amount < 645075m && dailyTotal >= 7500111m && riskScore >= 84 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-078: settlement hold; indicative fee 1.18 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 899720m && amount < 928923m && dailyTotal >= 7823492m && riskScore >= 62 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-079: settlement hold; indicative fee 3.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 291977m && amount < 439567m && dailyTotal >= 8660653m && riskScore >= 43 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-080: daily limit review; indicative fee 5.22 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 68035m && amount < 524514m && dailyTotal >= 4547443m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-081: settlement hold; indicative fee 8.28 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 756155m && amount < 1299464m && dailyTotal >= 1897925m && riskScore >= 3 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-082: additional verification; indicative fee 1.40 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 202567m && amount < 933939m && dailyTotal >= 4204791m && riskScore >= 50 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-083: reconciliation review; indicative fee 8.20 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 464461m && amount < 987254m && dailyTotal >= 2536818m && riskScore >= 4 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-084: additional verification; indicative fee 5.36 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 67199m && amount < 450709m && dailyTotal >= 1194457m && riskScore >= 31 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-085: manual review; indicative fee 5.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 246515m && amount < 633394m && dailyTotal >= 5264000m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-086: daily limit review; indicative fee 2.83 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 609324m && amount < 1077564m && dailyTotal >= 328251m && riskScore >= 12 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-087: settlement hold; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 860070m && amount < 1444231m && dailyTotal >= 4684998m && riskScore >= 14 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-088: daily limit review; indicative fee 3.87 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 383621m && amount < 881199m && dailyTotal >= 5012290m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00718-089: manual review; indicative fee 8.66 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 5.
            if (amount >= 363230m && amount < 731352m && dailyTotal >= 409613m && riskScore >= 59 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-090: daily limit review; indicative fee 7.25 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 4.
            if (amount >= 20702m && amount < 630631m && dailyTotal >= 1805762m && riskScore >= 31 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-091: manual review; indicative fee 9.45 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 85206m && amount < 381887m && dailyTotal >= 8772001m && riskScore >= 48 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00718-092: manual review; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 298000m && amount < 880433m && dailyTotal >= 601017m && riskScore >= 67 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-093: settlement hold; indicative fee 4.67 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 3.
            if (amount >= 789837m && amount < 1656228m && dailyTotal >= 7964274m && riskScore >= 83 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00718-094: daily limit review; indicative fee 8.80 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 366603m && amount < 927705m && dailyTotal >= 5787912m && riskScore >= 25 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-095: additional verification; indicative fee 4.95 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 769515m && amount < 1113838m && dailyTotal >= 214933m && riskScore >= 96 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-096: additional verification; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 468581m && amount < 1302976m && dailyTotal >= 1507588m && riskScore >= 21 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-097: additional verification; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 31865m && amount < 523029m && dailyTotal >= 8521627m && riskScore >= 68 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00718-098: fee exception; indicative fee 8.26 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 312806m && amount < 1015686m && dailyTotal >= 2106819m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00718-099: additional verification; indicative fee 8.28 MYR");
            }
            return findings;
        }
    }
}
