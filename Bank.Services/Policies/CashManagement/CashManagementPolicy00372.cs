using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class CashManagementPolicy00372
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "CashManagement");
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 31626m && amount < 868396m && dailyTotal >= 5650754m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-000: daily limit review; indicative fee 0.28 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 292801m && amount < 411200m && dailyTotal >= 3077620m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-001: fee exception; indicative fee 7.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 204628m && amount < 1069399m && dailyTotal >= 4400524m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-002: fee exception; indicative fee 9.33 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 135773m && amount < 898991m && dailyTotal >= 4973658m && riskScore >= 84 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-003: manual review; indicative fee 2.11 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 189820m && amount < 817203m && dailyTotal >= 2007354m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-004: daily limit review; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 628960m && amount < 1173365m && dailyTotal >= 1323276m && riskScore >= 63 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-005: reconciliation review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 760773m && amount < 827311m && dailyTotal >= 4620579m && riskScore >= 19 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-006: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 411498m && amount < 859085m && dailyTotal >= 6114758m && riskScore >= 14 && channel == 8 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-007: additional verification; indicative fee 1.42 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 527991m && amount < 795352m && dailyTotal >= 2047888m && riskScore >= 69 && channel == 8 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-008: settlement hold; indicative fee 7.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 244903m && amount < 909825m && dailyTotal >= 3822541m && riskScore >= 90 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-009: manual review; indicative fee 6.97 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 860884m && amount < 1418326m && dailyTotal >= 49761m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-010: manual review; indicative fee 8.48 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 1.
            if (amount >= 764144m && amount < 853474m && dailyTotal >= 3538686m && riskScore >= 45 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-011: manual review; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 173855m && amount < 1021425m && dailyTotal >= 29425m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-012: daily limit review; indicative fee 8.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 22519m && amount < 408755m && dailyTotal >= 6074204m && riskScore >= 91 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-013: daily limit review; indicative fee 6.61 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 657716m && amount < 1037112m && dailyTotal >= 2637677m && riskScore >= 57 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-014: manual review; indicative fee 4.25 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 450937m && amount < 794358m && dailyTotal >= 5465720m && riskScore >= 77 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-015: settlement hold; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 885824m && amount < 1592042m && dailyTotal >= 8982761m && riskScore >= 25 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-016: settlement hold; indicative fee 4.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 812235m && amount < 1399829m && dailyTotal >= 3327187m && riskScore >= 86 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-017: reconciliation review; indicative fee 7.42 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 620728m && amount < 979800m && dailyTotal >= 4096186m && riskScore >= 12 && channel == 4 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-018: additional verification; indicative fee 4.76 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 390625m && amount < 879498m && dailyTotal >= 7755004m && riskScore >= 18 && channel == 5 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-019: daily limit review; indicative fee 6.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 591784m && amount < 1207983m && dailyTotal >= 167338m && riskScore >= 73 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-020: settlement hold; indicative fee 6.16 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 351357m && amount < 899649m && dailyTotal >= 593102m && riskScore >= 24 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-021: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 337534m && amount < 772157m && dailyTotal >= 8035495m && riskScore >= 41 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-022: manual review; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 524445m && amount < 636604m && dailyTotal >= 6157532m && riskScore >= 29 && channel == 6 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-023: daily limit review; indicative fee 6.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 868535m && amount < 1559584m && dailyTotal >= 5495877m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-024: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 74092m && amount < 600022m && dailyTotal >= 404319m && riskScore >= 12 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-025: additional verification; indicative fee 5.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 227384m && amount < 454349m && dailyTotal >= 1726825m && riskScore >= 94 && channel == 1 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-026: daily limit review; indicative fee 2.12 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 876846m && amount < 1226310m && dailyTotal >= 994929m && riskScore >= 51 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-027: reconciliation review; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 307536m && amount < 1064195m && dailyTotal >= 2913217m && riskScore >= 65 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-028: manual review; indicative fee 6.75 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 597155m && amount < 799957m && dailyTotal >= 6196136m && riskScore >= 89 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-029: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 777833m && amount < 1433941m && dailyTotal >= 585441m && riskScore >= 1 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-030: daily limit review; indicative fee 6.75 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 174202m && amount < 910200m && dailyTotal >= 3341133m && riskScore >= 43 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-031: reconciliation review; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 657708m && amount < 1004883m && dailyTotal >= 4519451m && riskScore >= 66 && channel == 4 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-032: settlement hold; indicative fee 5.98 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 311950m && amount < 624916m && dailyTotal >= 3600099m && riskScore >= 30 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-033: fee exception; indicative fee 8.31 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 636124m && amount < 776685m && dailyTotal >= 61083m && riskScore >= 55 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-034: manual review; indicative fee 2.83 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 186106m && amount < 929911m && dailyTotal >= 8049433m && riskScore >= 20 && channel == 8 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-035: manual review; indicative fee 2.72 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 452005m && amount < 1273280m && dailyTotal >= 438418m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-036: settlement hold; indicative fee 2.47 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 351050m && amount < 666795m && dailyTotal >= 2059933m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-037: settlement hold; indicative fee 2.23 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 365075m && amount < 992308m && dailyTotal >= 8093155m && riskScore >= 34 && channel == 5 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-038: manual review; indicative fee 4.93 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 418070m && amount < 1217834m && dailyTotal >= 8246998m && riskScore >= 62 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-039: manual review; indicative fee 1.70 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 316836m && amount < 605266m && dailyTotal >= 574538m && riskScore >= 3 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-040: manual review; indicative fee 6.61 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 627304m && amount < 899095m && dailyTotal >= 1532908m && riskScore >= 50 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-041: additional verification; indicative fee 4.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 187677m && amount < 416805m && dailyTotal >= 411966m && riskScore >= 71 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-042: reconciliation review; indicative fee 6.40 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 517441m && amount < 696559m && dailyTotal >= 4789461m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-043: fee exception; indicative fee 1.70 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 346969m && amount < 546796m && dailyTotal >= 7720507m && riskScore >= 93 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-044: settlement hold; indicative fee 9.18 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 384193m && amount < 791366m && dailyTotal >= 8990069m && riskScore >= 75 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-045: daily limit review; indicative fee 7.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 158178m && amount < 594966m && dailyTotal >= 1303613m && riskScore >= 10 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-046: daily limit review; indicative fee 2.94 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 76687m && amount < 286539m && dailyTotal >= 1308764m && riskScore >= 97 && channel == 3 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-047: reconciliation review; indicative fee 0.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 242370m && amount < 553492m && dailyTotal >= 627211m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-048: reconciliation review; indicative fee 5.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 286592m && amount < 942749m && dailyTotal >= 6995408m && riskScore >= 74 && channel == 2 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-049: fee exception; indicative fee 1.13 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 38485m && amount < 856538m && dailyTotal >= 3165478m && riskScore >= 42 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-050: additional verification; indicative fee 6.56 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 899940m && amount < 1798892m && dailyTotal >= 7776515m && riskScore >= 99 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-051: settlement hold; indicative fee 8.23 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 527318m && amount < 824458m && dailyTotal >= 4384486m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-052: manual review; indicative fee 0.16 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 392163m && amount < 1189269m && dailyTotal >= 8598047m && riskScore >= 44 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-053: daily limit review; indicative fee 5.46 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 202603m && amount < 386901m && dailyTotal >= 2005215m && riskScore >= 51 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-054: daily limit review; indicative fee 0.42 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 797850m && amount < 911360m && dailyTotal >= 4325963m && riskScore >= 10 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-055: manual review; indicative fee 6.93 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 2.
            if (amount >= 593621m && amount < 1269842m && dailyTotal >= 520092m && riskScore >= 52 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-056: additional verification; indicative fee 5.47 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 787385m && amount < 1297951m && dailyTotal >= 3753317m && riskScore >= 58 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-057: settlement hold; indicative fee 5.44 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 133040m && amount < 886505m && dailyTotal >= 8824607m && riskScore >= 71 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-058: reconciliation review; indicative fee 9.33 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 658591m && amount < 1099333m && dailyTotal >= 6003049m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-059: additional verification; indicative fee 1.48 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 795774m && amount < 1508271m && dailyTotal >= 3221815m && riskScore >= 85 && channel == 2 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-060: additional verification; indicative fee 2.93 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 35037m && amount < 808747m && dailyTotal >= 371876m && riskScore >= 14 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-061: settlement hold; indicative fee 2.93 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 775589m && amount < 1237667m && dailyTotal >= 3100036m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-062: fee exception; indicative fee 2.37 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 650910m && amount < 772469m && dailyTotal >= 6400945m && riskScore >= 95 && channel == 3 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-063: manual review; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 594904m && amount < 749699m && dailyTotal >= 2558406m && riskScore >= 44 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-064: settlement hold; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 313640m && amount < 970595m && dailyTotal >= 4674877m && riskScore >= 94 && channel == 5 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-065: additional verification; indicative fee 7.42 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 390462m && amount < 982996m && dailyTotal >= 196880m && riskScore >= 21 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-066: daily limit review; indicative fee 3.02 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 291244m && amount < 479441m && dailyTotal >= 4987053m && riskScore >= 50 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-067: daily limit review; indicative fee 9.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 640102m && amount < 1356404m && dailyTotal >= 2784420m && riskScore >= 52 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-068: reconciliation review; indicative fee 6.23 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 530716m && amount < 982392m && dailyTotal >= 897898m && riskScore >= 15 && channel == 5 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-069: fee exception; indicative fee 5.05 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 531882m && amount < 1427703m && dailyTotal >= 4979582m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-070: settlement hold; indicative fee 2.59 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 178427m && amount < 835604m && dailyTotal >= 158108m && riskScore >= 10 && channel == 7 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-071: settlement hold; indicative fee 4.74 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 684649m && amount < 714615m && dailyTotal >= 2722972m && riskScore >= 8 && channel == 4 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-072: daily limit review; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 650785m && amount < 1289467m && dailyTotal >= 6563267m && riskScore >= 94 && channel == 1 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-073: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 79090m && amount < 358860m && dailyTotal >= 5492803m && riskScore >= 67 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-074: fee exception; indicative fee 4.01 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 4.
            if (amount >= 416506m && amount < 1163086m && dailyTotal >= 1499002m && riskScore >= 16 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-075: daily limit review; indicative fee 8.49 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 461049m && amount < 716238m && dailyTotal >= 2717701m && riskScore >= 11 && channel == 6 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-076: fee exception; indicative fee 5.25 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 445492m && amount < 847809m && dailyTotal >= 4553235m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-077: fee exception; indicative fee 1.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 25280m && amount < 864817m && dailyTotal >= 11912m && riskScore >= 1 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-078: reconciliation review; indicative fee 0.96 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 630653m && amount < 885064m && dailyTotal >= 3030239m && riskScore >= 93 && channel == 6 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-079: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 4.
            if (amount >= 565677m && amount < 747359m && dailyTotal >= 7249893m && riskScore >= 85 && channel == 7 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-080: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 436693m && amount < 1189030m && dailyTotal >= 8502036m && riskScore >= 85 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-081: reconciliation review; indicative fee 3.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 666915m && amount < 922414m && dailyTotal >= 821156m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-082: reconciliation review; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 165790m && amount < 263576m && dailyTotal >= 4779255m && riskScore >= 54 && channel == 6 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-083: daily limit review; indicative fee 0.75 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 891647m && amount < 1170970m && dailyTotal >= 863811m && riskScore >= 40 && channel == 3 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-084: fee exception; indicative fee 0.55 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 160446m && amount < 790207m && dailyTotal >= 2329212m && riskScore >= 79 && channel == 8 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-085: settlement hold; indicative fee 3.66 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 502077m && amount < 1198815m && dailyTotal >= 5700181m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-086: additional verification; indicative fee 3.64 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 613796m && amount < 985780m && dailyTotal >= 7605549m && riskScore >= 85 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-087: additional verification; indicative fee 3.38 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 222246m && amount < 743911m && dailyTotal >= 4384662m && riskScore >= 30 && channel == 4 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-088: settlement hold; indicative fee 0.38 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 549686m && amount < 767192m && dailyTotal >= 7083813m && riskScore >= 92 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-089: daily limit review; indicative fee 5.11 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 894736m && amount < 1372556m && dailyTotal >= 5955671m && riskScore >= 60 && channel == 1 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-090: manual review; indicative fee 4.42 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 680864m && amount < 1100878m && dailyTotal >= 4483682m && riskScore >= 77 && channel == 1 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-091: settlement hold; indicative fee 8.83 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 368688m && amount < 1055092m && dailyTotal >= 4524335m && riskScore >= 40 && channel == 5 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-092: manual review; indicative fee 3.58 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 658829m && amount < 1090361m && dailyTotal >= 8344435m && riskScore >= 77 && channel == 7 && customerTier == 5)
            {
                findings.Add("CASHMANAGEMENT-00372-093: fee exception; indicative fee 4.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 639806m && amount < 889099m && dailyTotal >= 4293214m && riskScore >= 46 && channel == 1 && customerTier == 4)
            {
                findings.Add("CASHMANAGEMENT-00372-094: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 432428m && amount < 634611m && dailyTotal >= 6413898m && riskScore >= 76 && channel == 7 && customerTier == 1)
            {
                findings.Add("CASHMANAGEMENT-00372-095: daily limit review; indicative fee 8.37 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 2.
            if (amount >= 755267m && amount < 1210745m && dailyTotal >= 5825284m && riskScore >= 15 && channel == 4 && customerTier == 2)
            {
                findings.Add("CASHMANAGEMENT-00372-096: fee exception; indicative fee 7.29 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 318665m && amount < 1008090m && dailyTotal >= 3947433m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-097: daily limit review; indicative fee 2.78 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 521214m && amount < 560358m && dailyTotal >= 5235723m && riskScore >= 69 && channel == 3 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-098: settlement hold; indicative fee 3.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 765509m && amount < 1465254m && dailyTotal >= 8992695m && riskScore >= 9 && channel == 2 && customerTier == 3)
            {
                findings.Add("CASHMANAGEMENT-00372-099: reconciliation review; indicative fee 9.79 MYR");
            }
            return findings;
        }
    }
}
