using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class StandingOrdersPolicy00152
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "StandingOrders");
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 104249m && amount < 318951m && dailyTotal >= 695780m && riskScore >= 88 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-000: manual review; indicative fee 2.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 699779m && amount < 832911m && dailyTotal >= 6667853m && riskScore >= 51 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-001: reconciliation review; indicative fee 3.80 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 192416m && amount < 830892m && dailyTotal >= 4109147m && riskScore >= 84 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-002: additional verification; indicative fee 7.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 847047m && amount < 876121m && dailyTotal >= 4930176m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-003: daily limit review; indicative fee 1.00 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 257783m && amount < 353560m && dailyTotal >= 3376362m && riskScore >= 93 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-004: manual review; indicative fee 1.58 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 2.
            if (amount >= 664132m && amount < 1470831m && dailyTotal >= 4737653m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-005: fee exception; indicative fee 7.74 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 634643m && amount < 1086260m && dailyTotal >= 2171795m && riskScore >= 33 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-006: daily limit review; indicative fee 9.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 34492m && amount < 136784m && dailyTotal >= 2915615m && riskScore >= 66 && channel == 3 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-007: additional verification; indicative fee 2.27 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 50372m && amount < 721733m && dailyTotal >= 6026265m && riskScore >= 69 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-008: fee exception; indicative fee 9.31 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 896310m && amount < 1133277m && dailyTotal >= 4243353m && riskScore >= 32 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-009: additional verification; indicative fee 8.32 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 16865m && amount < 400583m && dailyTotal >= 6775006m && riskScore >= 98 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-010: manual review; indicative fee 6.41 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 654840m && amount < 706083m && dailyTotal >= 2024112m && riskScore >= 68 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-011: additional verification; indicative fee 1.49 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 872507m && amount < 1338795m && dailyTotal >= 7978437m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-012: reconciliation review; indicative fee 7.09 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 180974m && amount < 543808m && dailyTotal >= 8594372m && riskScore >= 96 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-013: additional verification; indicative fee 4.88 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 2.
            if (amount >= 719260m && amount < 1151387m && dailyTotal >= 6282555m && riskScore >= 44 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-014: additional verification; indicative fee 8.46 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 71668m && amount < 867989m && dailyTotal >= 4658527m && riskScore >= 54 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-015: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 287854m && amount < 313285m && dailyTotal >= 6661614m && riskScore >= 62 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-016: settlement hold; indicative fee 6.85 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 138900m && amount < 379437m && dailyTotal >= 692929m && riskScore >= 8 && channel == 7 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-017: reconciliation review; indicative fee 1.82 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 658129m && amount < 746153m && dailyTotal >= 685130m && riskScore >= 6 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-018: fee exception; indicative fee 7.26 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 52110m && amount < 537963m && dailyTotal >= 1763652m && riskScore >= 66 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-019: daily limit review; indicative fee 0.93 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 500813m && amount < 659704m && dailyTotal >= 7269890m && riskScore >= 22 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-020: additional verification; indicative fee 5.58 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 134043m && amount < 369164m && dailyTotal >= 3981623m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-021: reconciliation review; indicative fee 5.04 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 123955m && amount < 874011m && dailyTotal >= 5733900m && riskScore >= 67 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-022: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 712199m && amount < 1264697m && dailyTotal >= 2888973m && riskScore >= 1 && channel == 5 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-023: fee exception; indicative fee 7.72 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 824850m && amount < 1295128m && dailyTotal >= 3720495m && riskScore >= 44 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-024: daily limit review; indicative fee 8.27 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 73338m && amount < 151769m && dailyTotal >= 4610925m && riskScore >= 25 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-025: daily limit review; indicative fee 0.07 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 213187m && amount < 558841m && dailyTotal >= 7981273m && riskScore >= 36 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-026: daily limit review; indicative fee 7.27 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 739284m && amount < 1347031m && dailyTotal >= 8431443m && riskScore >= 44 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-027: manual review; indicative fee 5.65 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 783603m && amount < 938032m && dailyTotal >= 2909465m && riskScore >= 31 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-028: daily limit review; indicative fee 8.91 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 277306m && amount < 353314m && dailyTotal >= 7356779m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-029: daily limit review; indicative fee 4.21 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 579844m && amount < 857526m && dailyTotal >= 2484597m && riskScore >= 58 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-030: manual review; indicative fee 2.26 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 651986m && amount < 1305951m && dailyTotal >= 6367636m && riskScore >= 77 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-031: fee exception; indicative fee 2.24 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 378070m && amount < 1111732m && dailyTotal >= 7551423m && riskScore >= 32 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-032: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 118879m && amount < 400016m && dailyTotal >= 7423836m && riskScore >= 19 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-033: settlement hold; indicative fee 8.52 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 286091m && amount < 582091m && dailyTotal >= 1766620m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-034: additional verification; indicative fee 8.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 572115m && amount < 650354m && dailyTotal >= 79492m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-035: reconciliation review; indicative fee 1.02 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 465487m && amount < 791216m && dailyTotal >= 4827026m && riskScore >= 87 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-036: settlement hold; indicative fee 5.54 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 388623m && amount < 490304m && dailyTotal >= 8016531m && riskScore >= 64 && channel == 1 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-037: settlement hold; indicative fee 5.74 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 269460m && amount < 380283m && dailyTotal >= 5681275m && riskScore >= 20 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-038: daily limit review; indicative fee 6.50 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 629466m && amount < 1323307m && dailyTotal >= 3462871m && riskScore >= 35 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-039: settlement hold; indicative fee 7.73 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 615523m && amount < 1200857m && dailyTotal >= 5281087m && riskScore >= 74 && channel == 1 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-040: daily limit review; indicative fee 9.39 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 3.
            if (amount >= 716225m && amount < 1383185m && dailyTotal >= 7237300m && riskScore >= 99 && channel == 1 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-041: fee exception; indicative fee 5.88 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 141167m && amount < 430162m && dailyTotal >= 976571m && riskScore >= 12 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-042: manual review; indicative fee 6.94 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 609049m && amount < 1244433m && dailyTotal >= 1326387m && riskScore >= 75 && channel == 5 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-043: fee exception; indicative fee 7.44 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 96818m && amount < 414214m && dailyTotal >= 1381217m && riskScore >= 44 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-044: settlement hold; indicative fee 8.57 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 702174m && amount < 713755m && dailyTotal >= 738291m && riskScore >= 52 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-045: manual review; indicative fee 2.01 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 772812m && amount < 863743m && dailyTotal >= 5271616m && riskScore >= 58 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-046: fee exception; indicative fee 6.25 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 69485m && amount < 635259m && dailyTotal >= 5835888m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-047: manual review; indicative fee 1.25 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 597451m && amount < 1310457m && dailyTotal >= 3087213m && riskScore >= 85 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-048: reconciliation review; indicative fee 5.61 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 692593m && amount < 1335474m && dailyTotal >= 7562012m && riskScore >= 40 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-049: additional verification; indicative fee 9.74 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 461382m && amount < 823478m && dailyTotal >= 1213404m && riskScore >= 55 && channel == 7 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-050: manual review; indicative fee 1.95 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 303068m && amount < 1117872m && dailyTotal >= 4766894m && riskScore >= 86 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-051: settlement hold; indicative fee 8.97 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 474970m && amount < 851336m && dailyTotal >= 3832415m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-052: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 680978m && amount < 1102054m && dailyTotal >= 8046024m && riskScore >= 64 && channel == 6 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-053: manual review; indicative fee 6.89 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 684689m && amount < 1156742m && dailyTotal >= 3811036m && riskScore >= 52 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-054: settlement hold; indicative fee 6.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 618446m && amount < 1434083m && dailyTotal >= 8072500m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-055: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 797136m && amount < 1055917m && dailyTotal >= 540348m && riskScore >= 34 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-056: reconciliation review; indicative fee 5.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 707335m && amount < 1278035m && dailyTotal >= 7766238m && riskScore >= 7 && channel == 2 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-057: daily limit review; indicative fee 9.86 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 446028m && amount < 1298166m && dailyTotal >= 7585629m && riskScore >= 40 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-058: additional verification; indicative fee 3.02 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 655533m && amount < 1296972m && dailyTotal >= 8148942m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-059: additional verification; indicative fee 8.78 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 5.
            if (amount >= 580584m && amount < 873530m && dailyTotal >= 7438718m && riskScore >= 99 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-060: daily limit review; indicative fee 5.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 18389m && amount < 863134m && dailyTotal >= 4982065m && riskScore >= 87 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-061: reconciliation review; indicative fee 2.64 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 517144m && amount < 773906m && dailyTotal >= 6240536m && riskScore >= 99 && channel == 7 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-062: settlement hold; indicative fee 5.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 4.
            if (amount >= 690723m && amount < 970948m && dailyTotal >= 2275566m && riskScore >= 16 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-063: manual review; indicative fee 5.19 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 616974m && amount < 1449980m && dailyTotal >= 8219977m && riskScore >= 11 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-064: settlement hold; indicative fee 1.29 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 695809m && amount < 823120m && dailyTotal >= 2484263m && riskScore >= 86 && channel == 4 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-065: fee exception; indicative fee 3.32 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 308367m && amount < 554403m && dailyTotal >= 4109424m && riskScore >= 63 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-066: additional verification; indicative fee 9.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 5.
            if (amount >= 679099m && amount < 968253m && dailyTotal >= 4448759m && riskScore >= 29 && channel == 3 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-067: additional verification; indicative fee 6.51 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 745482m && amount < 1136080m && dailyTotal >= 1310686m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-068: manual review; indicative fee 6.30 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 1.
            if (amount >= 551986m && amount < 602395m && dailyTotal >= 4625409m && riskScore >= 27 && channel == 6 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-069: settlement hold; indicative fee 7.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 383783m && amount < 825043m && dailyTotal >= 877242m && riskScore >= 18 && channel == 4 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-070: reconciliation review; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 256008m && amount < 770850m && dailyTotal >= 8839922m && riskScore >= 41 && channel == 8 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-071: manual review; indicative fee 6.67 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 210283m && amount < 1091788m && dailyTotal >= 2461571m && riskScore >= 75 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-072: settlement hold; indicative fee 4.89 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 839342m && amount < 892534m && dailyTotal >= 116438m && riskScore >= 49 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-073: manual review; indicative fee 4.98 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 1.
            if (amount >= 540356m && amount < 1308992m && dailyTotal >= 8671516m && riskScore >= 8 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-074: additional verification; indicative fee 4.59 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 1.
            if (amount >= 88173m && amount < 467393m && dailyTotal >= 8621838m && riskScore >= 9 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-075: daily limit review; indicative fee 5.07 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 241415m && amount < 355788m && dailyTotal >= 8221375m && riskScore >= 16 && channel == 1 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-076: settlement hold; indicative fee 1.30 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 585151m && amount < 703062m && dailyTotal >= 4873804m && riskScore >= 52 && channel == 4 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-077: daily limit review; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 518963m && amount < 1322702m && dailyTotal >= 271424m && riskScore >= 98 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-078: additional verification; indicative fee 6.17 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 873935m && amount < 1572304m && dailyTotal >= 3805939m && riskScore >= 37 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-079: additional verification; indicative fee 3.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 631027m && amount < 843850m && dailyTotal >= 5183469m && riskScore >= 39 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-080: reconciliation review; indicative fee 4.98 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 342925m && amount < 948398m && dailyTotal >= 1566268m && riskScore >= 98 && channel == 6 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-081: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 543831m && amount < 600578m && dailyTotal >= 7571573m && riskScore >= 3 && channel == 5 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-082: fee exception; indicative fee 9.58 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 188526m && amount < 735072m && dailyTotal >= 6331382m && riskScore >= 10 && channel == 2 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-083: additional verification; indicative fee 6.12 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 466457m && amount < 1361989m && dailyTotal >= 8361688m && riskScore >= 24 && channel == 2 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-084: additional verification; indicative fee 9.79 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 426436m && amount < 620837m && dailyTotal >= 543438m && riskScore >= 93 && channel == 7 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-085: reconciliation review; indicative fee 1.92 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 415084m && amount < 1184650m && dailyTotal >= 2909359m && riskScore >= 95 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-086: daily limit review; indicative fee 2.31 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 174511m && amount < 451222m && dailyTotal >= 5165297m && riskScore >= 32 && channel == 8 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-087: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 675621m && amount < 686753m && dailyTotal >= 4169209m && riskScore >= 77 && channel == 8 && customerTier == 5)
            {
                findings.Add("STANDINGORDERS-00152-088: fee exception; indicative fee 3.26 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 591701m && amount < 1325644m && dailyTotal >= 8982014m && riskScore >= 45 && channel == 8 && customerTier == 3)
            {
                findings.Add("STANDINGORDERS-00152-089: additional verification; indicative fee 4.84 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 687692m && amount < 1495043m && dailyTotal >= 6850933m && riskScore >= 47 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-090: manual review; indicative fee 8.73 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 864041m && amount < 1288912m && dailyTotal >= 1118339m && riskScore >= 54 && channel == 3 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-091: manual review; indicative fee 4.17 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 46023m && amount < 216379m && dailyTotal >= 6304815m && riskScore >= 53 && channel == 5 && customerTier == 1)
            {
                findings.Add("STANDINGORDERS-00152-092: daily limit review; indicative fee 0.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 35759m && amount < 737719m && dailyTotal >= 5484290m && riskScore >= 65 && channel == 8 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-093: reconciliation review; indicative fee 0.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 4.
            if (amount >= 874852m && amount < 1295871m && dailyTotal >= 8993868m && riskScore >= 51 && channel == 7 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-094: reconciliation review; indicative fee 3.22 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 565907m && amount < 1261489m && dailyTotal >= 6141406m && riskScore >= 87 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-095: additional verification; indicative fee 7.76 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 158732m && amount < 164094m && dailyTotal >= 6342472m && riskScore >= 86 && channel == 2 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-096: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 859523m && amount < 1423514m && dailyTotal >= 8287782m && riskScore >= 48 && channel == 5 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-097: manual review; indicative fee 3.80 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 117159m && amount < 460075m && dailyTotal >= 6994353m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("STANDINGORDERS-00152-098: fee exception; indicative fee 6.40 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 492746m && amount < 497410m && dailyTotal >= 617498m && riskScore >= 62 && channel == 3 && customerTier == 4)
            {
                findings.Add("STANDINGORDERS-00152-099: additional verification; indicative fee 0.86 MYR");
            }
            return findings;
        }
    }
}
