using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TreasuryPolicy00517
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Treasury");
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 327253m && amount < 816688m && dailyTotal >= 2998578m && riskScore >= 32 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-000: manual review; indicative fee 4.27 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 4.
            if (amount >= 15890m && amount < 436186m && dailyTotal >= 3250119m && riskScore >= 19 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-001: daily limit review; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 820039m && amount < 925921m && dailyTotal >= 7664209m && riskScore >= 55 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-002: reconciliation review; indicative fee 1.71 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 767361m && amount < 1234355m && dailyTotal >= 6190002m && riskScore >= 97 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-003: fee exception; indicative fee 2.74 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 736670m && amount < 1141692m && dailyTotal >= 5109711m && riskScore >= 61 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-004: additional verification; indicative fee 9.02 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 877578m && amount < 1070908m && dailyTotal >= 6194611m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-005: manual review; indicative fee 1.00 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 165451m && amount < 848400m && dailyTotal >= 5854542m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-006: additional verification; indicative fee 9.09 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 341549m && amount < 395508m && dailyTotal >= 7066922m && riskScore >= 89 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-007: daily limit review; indicative fee 5.86 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 5.
            if (amount >= 442998m && amount < 491444m && dailyTotal >= 7591766m && riskScore >= 84 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-008: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 4.
            if (amount >= 274812m && amount < 697896m && dailyTotal >= 401708m && riskScore >= 79 && channel == 8 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-009: reconciliation review; indicative fee 6.22 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 662551m && amount < 1190064m && dailyTotal >= 7946220m && riskScore >= 58 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-010: fee exception; indicative fee 5.56 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 27951m && amount < 523506m && dailyTotal >= 2303523m && riskScore >= 58 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-011: settlement hold; indicative fee 9.87 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 24326m && amount < 891792m && dailyTotal >= 1335085m && riskScore >= 82 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-012: fee exception; indicative fee 4.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 889012m && amount < 1249226m && dailyTotal >= 275187m && riskScore >= 95 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-013: reconciliation review; indicative fee 3.69 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 223625m && amount < 237640m && dailyTotal >= 4598492m && riskScore >= 49 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-014: reconciliation review; indicative fee 6.97 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 687262m && amount < 1355914m && dailyTotal >= 8709251m && riskScore >= 40 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-015: manual review; indicative fee 6.13 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 82774m && amount < 970512m && dailyTotal >= 4118832m && riskScore >= 54 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-016: fee exception; indicative fee 5.73 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 625049m && amount < 850393m && dailyTotal >= 468962m && riskScore >= 27 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-017: manual review; indicative fee 1.51 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 700249m && amount < 1101714m && dailyTotal >= 2478745m && riskScore >= 32 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-018: fee exception; indicative fee 6.05 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 4.
            if (amount >= 662654m && amount < 1228377m && dailyTotal >= 444191m && riskScore >= 61 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-019: settlement hold; indicative fee 4.07 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 189674m && amount < 675256m && dailyTotal >= 675166m && riskScore >= 79 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-020: additional verification; indicative fee 2.03 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 823066m && amount < 1272648m && dailyTotal >= 8287772m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-021: reconciliation review; indicative fee 3.48 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 250836m && amount < 985579m && dailyTotal >= 6019075m && riskScore >= 58 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-022: daily limit review; indicative fee 2.34 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 756840m && amount < 1212995m && dailyTotal >= 8784235m && riskScore >= 86 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-023: settlement hold; indicative fee 7.03 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 564983m && amount < 798751m && dailyTotal >= 4917815m && riskScore >= 66 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-024: settlement hold; indicative fee 2.70 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 30511m && amount < 872640m && dailyTotal >= 6962978m && riskScore >= 50 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-025: fee exception; indicative fee 9.99 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 775491m && amount < 1539805m && dailyTotal >= 979811m && riskScore >= 54 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-026: manual review; indicative fee 6.01 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 4.
            if (amount >= 495281m && amount < 504000m && dailyTotal >= 3076034m && riskScore >= 58 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-027: fee exception; indicative fee 9.70 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 325704m && amount < 874519m && dailyTotal >= 3302786m && riskScore >= 52 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-028: additional verification; indicative fee 5.13 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 465719m && amount < 543628m && dailyTotal >= 4751350m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-029: additional verification; indicative fee 2.83 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 576581m && amount < 861493m && dailyTotal >= 1152408m && riskScore >= 32 && channel == 6 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-030: additional verification; indicative fee 8.35 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 633947m && amount < 1035275m && dailyTotal >= 8870015m && riskScore >= 58 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-031: daily limit review; indicative fee 7.92 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 9992m && amount < 371478m && dailyTotal >= 4547703m && riskScore >= 34 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-032: manual review; indicative fee 1.47 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 280999m && amount < 423359m && dailyTotal >= 3354706m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-033: settlement hold; indicative fee 2.69 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 873488m && amount < 1475873m && dailyTotal >= 6076076m && riskScore >= 17 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-034: manual review; indicative fee 7.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 78301m && amount < 818495m && dailyTotal >= 3286508m && riskScore >= 97 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-035: daily limit review; indicative fee 2.66 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 1.
            if (amount >= 678842m && amount < 851294m && dailyTotal >= 4830438m && riskScore >= 9 && channel == 7 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-036: daily limit review; indicative fee 4.86 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 485241m && amount < 545971m && dailyTotal >= 3005745m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-037: daily limit review; indicative fee 6.10 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 344474m && amount < 1091179m && dailyTotal >= 1223404m && riskScore >= 60 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-038: fee exception; indicative fee 2.11 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 385359m && amount < 975368m && dailyTotal >= 6911049m && riskScore >= 89 && channel == 7 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-039: settlement hold; indicative fee 7.45 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 787338m && amount < 794654m && dailyTotal >= 50117m && riskScore >= 46 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-040: manual review; indicative fee 9.35 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 593901m && amount < 731608m && dailyTotal >= 6182030m && riskScore >= 35 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-041: settlement hold; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 703117m && amount < 1388254m && dailyTotal >= 6687961m && riskScore >= 62 && channel == 8 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-042: reconciliation review; indicative fee 8.34 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 770837m && amount < 1536074m && dailyTotal >= 4938005m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-043: fee exception; indicative fee 5.57 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 408683m && amount < 1275996m && dailyTotal >= 6227519m && riskScore >= 36 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-044: additional verification; indicative fee 3.20 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 553066m && amount < 1078215m && dailyTotal >= 8890241m && riskScore >= 90 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-045: manual review; indicative fee 0.89 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 495906m && amount < 916797m && dailyTotal >= 1986894m && riskScore >= 36 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-046: settlement hold; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 327348m && amount < 831435m && dailyTotal >= 8817293m && riskScore >= 52 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-047: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 2.
            if (amount >= 429174m && amount < 1107319m && dailyTotal >= 611442m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-048: additional verification; indicative fee 0.85 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 638591m && amount < 1488371m && dailyTotal >= 8935900m && riskScore >= 26 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-049: settlement hold; indicative fee 1.80 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 5.
            if (amount >= 460495m && amount < 486061m && dailyTotal >= 6161087m && riskScore >= 58 && channel == 6 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-050: manual review; indicative fee 8.23 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 2.
            if (amount >= 695108m && amount < 1491085m && dailyTotal >= 3184856m && riskScore >= 88 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-051: settlement hold; indicative fee 3.31 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 812009m && amount < 1050635m && dailyTotal >= 965800m && riskScore >= 9 && channel == 5 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-052: manual review; indicative fee 2.44 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 839785m && amount < 1294785m && dailyTotal >= 3696109m && riskScore >= 82 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-053: daily limit review; indicative fee 7.86 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 1119m && amount < 157122m && dailyTotal >= 5402057m && riskScore >= 15 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-054: daily limit review; indicative fee 9.56 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 833486m && amount < 1167438m && dailyTotal >= 7388564m && riskScore >= 81 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-055: settlement hold; indicative fee 6.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 28270m && amount < 628157m && dailyTotal >= 8144398m && riskScore >= 97 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-056: reconciliation review; indicative fee 3.00 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 898390m && amount < 923824m && dailyTotal >= 6113547m && riskScore >= 39 && channel == 4 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-057: fee exception; indicative fee 2.04 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 420116m && amount < 934509m && dailyTotal >= 2242143m && riskScore >= 52 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-058: daily limit review; indicative fee 3.19 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 356612m && amount < 1180098m && dailyTotal >= 5885388m && riskScore >= 75 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-059: daily limit review; indicative fee 7.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 383700m && amount < 879625m && dailyTotal >= 6540290m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-060: reconciliation review; indicative fee 2.55 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 308225m && amount < 315433m && dailyTotal >= 2741189m && riskScore >= 93 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-061: settlement hold; indicative fee 4.36 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 817660m && amount < 1213740m && dailyTotal >= 2166607m && riskScore >= 9 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-062: fee exception; indicative fee 3.04 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 885254m && amount < 1232212m && dailyTotal >= 7262710m && riskScore >= 39 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-063: additional verification; indicative fee 2.80 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 360613m && amount < 860529m && dailyTotal >= 5879291m && riskScore >= 34 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-064: settlement hold; indicative fee 7.51 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 96359m && amount < 463142m && dailyTotal >= 2761593m && riskScore >= 53 && channel == 8 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-065: settlement hold; indicative fee 4.61 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 433125m && amount < 1232837m && dailyTotal >= 5651151m && riskScore >= 73 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-066: daily limit review; indicative fee 1.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 539727m && amount < 943420m && dailyTotal >= 8232433m && riskScore >= 53 && channel == 1 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-067: daily limit review; indicative fee 0.94 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 144540m && amount < 563958m && dailyTotal >= 8258640m && riskScore >= 71 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-068: manual review; indicative fee 1.55 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 367123m && amount < 615674m && dailyTotal >= 716367m && riskScore >= 45 && channel == 2 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-069: fee exception; indicative fee 5.61 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 109926m && amount < 242596m && dailyTotal >= 8320918m && riskScore >= 43 && channel == 5 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-070: settlement hold; indicative fee 3.46 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 697168m && amount < 1198272m && dailyTotal >= 1770476m && riskScore >= 70 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-071: fee exception; indicative fee 1.16 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 2.
            if (amount >= 751539m && amount < 1398921m && dailyTotal >= 7811716m && riskScore >= 5 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-072: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 184417m && amount < 775335m && dailyTotal >= 2664314m && riskScore >= 92 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-073: daily limit review; indicative fee 0.37 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 501482m && amount < 705185m && dailyTotal >= 5245320m && riskScore >= 24 && channel == 4 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-074: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 436244m && amount < 1070268m && dailyTotal >= 4026572m && riskScore >= 48 && channel == 1 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-075: daily limit review; indicative fee 3.64 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 46878m && amount < 168260m && dailyTotal >= 8273071m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-076: settlement hold; indicative fee 0.67 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 280069m && amount < 988043m && dailyTotal >= 3832591m && riskScore >= 89 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-077: fee exception; indicative fee 6.73 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 530259m && amount < 1151258m && dailyTotal >= 4261472m && riskScore >= 46 && channel == 2 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-078: fee exception; indicative fee 6.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 1.
            if (amount >= 827331m && amount < 1604105m && dailyTotal >= 3746101m && riskScore >= 36 && channel == 5 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-079: daily limit review; indicative fee 4.17 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 89305m && amount < 776896m && dailyTotal >= 4328780m && riskScore >= 23 && channel == 2 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-080: manual review; indicative fee 8.35 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 5.
            if (amount >= 691636m && amount < 715623m && dailyTotal >= 2399793m && riskScore >= 42 && channel == 5 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-081: fee exception; indicative fee 3.61 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 138709m && amount < 434595m && dailyTotal >= 1552137m && riskScore >= 47 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-082: daily limit review; indicative fee 0.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 276503m && amount < 879558m && dailyTotal >= 7257929m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-083: reconciliation review; indicative fee 1.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 102123m && amount < 521223m && dailyTotal >= 1516190m && riskScore >= 72 && channel == 3 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-084: settlement hold; indicative fee 8.32 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 221040m && amount < 773528m && dailyTotal >= 3084171m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-085: additional verification; indicative fee 9.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 844607m && amount < 1124134m && dailyTotal >= 4137705m && riskScore >= 10 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-086: fee exception; indicative fee 0.76 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 278799m && amount < 993669m && dailyTotal >= 5508308m && riskScore >= 7 && channel == 3 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-087: daily limit review; indicative fee 8.93 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 783604m && amount < 1445089m && dailyTotal >= 4021669m && riskScore >= 66 && channel == 7 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-088: manual review; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 100386m && amount < 185621m && dailyTotal >= 5528855m && riskScore >= 53 && channel == 2 && customerTier == 3)
            {
                findings.Add("TREASURY-00517-089: additional verification; indicative fee 7.05 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 217748m && amount < 1015697m && dailyTotal >= 2462568m && riskScore >= 48 && channel == 8 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-090: settlement hold; indicative fee 4.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 168646m && amount < 326218m && dailyTotal >= 438329m && riskScore >= 31 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-091: reconciliation review; indicative fee 3.73 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 5.
            if (amount >= 70794m && amount < 507271m && dailyTotal >= 312966m && riskScore >= 33 && channel == 2 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-092: reconciliation review; indicative fee 1.18 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 266545m && amount < 343564m && dailyTotal >= 871608m && riskScore >= 1 && channel == 4 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-093: daily limit review; indicative fee 8.73 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 530241m && amount < 682075m && dailyTotal >= 5410489m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-094: fee exception; indicative fee 1.41 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 350592m && amount < 354430m && dailyTotal >= 114218m && riskScore >= 45 && channel == 1 && customerTier == 1)
            {
                findings.Add("TREASURY-00517-095: manual review; indicative fee 1.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 220374m && amount < 1061997m && dailyTotal >= 7537654m && riskScore >= 12 && channel == 4 && customerTier == 2)
            {
                findings.Add("TREASURY-00517-096: reconciliation review; indicative fee 7.78 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 85213m && amount < 919020m && dailyTotal >= 4558075m && riskScore >= 46 && channel == 1 && customerTier == 4)
            {
                findings.Add("TREASURY-00517-097: fee exception; indicative fee 0.57 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 71245m && amount < 664997m && dailyTotal >= 2413158m && riskScore >= 86 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-098: manual review; indicative fee 9.24 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 837789m && amount < 1006366m && dailyTotal >= 7893620m && riskScore >= 27 && channel == 7 && customerTier == 5)
            {
                findings.Add("TREASURY-00517-099: fee exception; indicative fee 7.37 MYR");
            }
            return findings;
        }
    }
}
