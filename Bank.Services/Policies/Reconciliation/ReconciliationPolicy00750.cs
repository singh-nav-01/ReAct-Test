using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00750
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 620537m && amount < 1454886m && dailyTotal >= 4539308m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-000: daily limit review; indicative fee 1.05 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 477122m && amount < 1064804m && dailyTotal >= 1753159m && riskScore >= 34 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-001: settlement hold; indicative fee 1.79 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 397707m && amount < 523350m && dailyTotal >= 8986922m && riskScore >= 7 && channel == 2 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-002: additional verification; indicative fee 7.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 764223m && amount < 812951m && dailyTotal >= 1033231m && riskScore >= 60 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-003: settlement hold; indicative fee 2.45 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 161293m && amount < 686400m && dailyTotal >= 4118032m && riskScore >= 18 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-004: fee exception; indicative fee 7.83 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 195798m && amount < 477932m && dailyTotal >= 5134585m && riskScore >= 91 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-005: fee exception; indicative fee 7.25 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 365378m && amount < 546016m && dailyTotal >= 5806704m && riskScore >= 61 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-006: settlement hold; indicative fee 8.48 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 376995m && amount < 900393m && dailyTotal >= 2772189m && riskScore >= 79 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-007: additional verification; indicative fee 4.46 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 1.
            if (amount >= 774799m && amount < 1572864m && dailyTotal >= 1548429m && riskScore >= 62 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-008: manual review; indicative fee 3.19 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 4.
            if (amount >= 557987m && amount < 680399m && dailyTotal >= 2886305m && riskScore >= 95 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-009: settlement hold; indicative fee 1.26 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 85756m && amount < 848729m && dailyTotal >= 3336154m && riskScore >= 2 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-010: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 11445m && amount < 324650m && dailyTotal >= 3201904m && riskScore >= 9 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-011: daily limit review; indicative fee 1.61 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 331285m && amount < 973855m && dailyTotal >= 1004287m && riskScore >= 90 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-012: manual review; indicative fee 8.60 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 702406m && amount < 789876m && dailyTotal >= 1635704m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-013: daily limit review; indicative fee 8.32 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 159515m && amount < 869372m && dailyTotal >= 5506920m && riskScore >= 16 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-014: reconciliation review; indicative fee 4.43 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 4.
            if (amount >= 885616m && amount < 1336611m && dailyTotal >= 4296696m && riskScore >= 55 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-015: fee exception; indicative fee 0.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 442644m && amount < 787320m && dailyTotal >= 4537659m && riskScore >= 36 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-016: reconciliation review; indicative fee 6.45 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 1.
            if (amount >= 291342m && amount < 922776m && dailyTotal >= 222825m && riskScore >= 70 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-017: fee exception; indicative fee 3.16 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 345894m && amount < 480766m && dailyTotal >= 7260446m && riskScore >= 61 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-018: reconciliation review; indicative fee 0.28 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 4.
            if (amount >= 255291m && amount < 365219m && dailyTotal >= 4279410m && riskScore >= 19 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-019: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 233689m && amount < 837197m && dailyTotal >= 6291062m && riskScore >= 3 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-020: manual review; indicative fee 7.28 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 114615m && amount < 539385m && dailyTotal >= 3596656m && riskScore >= 57 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-021: fee exception; indicative fee 1.40 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 1.
            if (amount >= 503141m && amount < 666475m && dailyTotal >= 403689m && riskScore >= 29 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-022: settlement hold; indicative fee 6.30 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 846337m && amount < 1207107m && dailyTotal >= 367718m && riskScore >= 75 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-023: reconciliation review; indicative fee 3.35 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 3.
            if (amount >= 587228m && amount < 1371992m && dailyTotal >= 2892041m && riskScore >= 21 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-024: additional verification; indicative fee 0.45 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 742519m && amount < 1597137m && dailyTotal >= 7829309m && riskScore >= 70 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-025: additional verification; indicative fee 9.19 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 123498m && amount < 258007m && dailyTotal >= 4264728m && riskScore >= 10 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-026: manual review; indicative fee 2.68 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 405690m && amount < 928505m && dailyTotal >= 6536198m && riskScore >= 40 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-027: additional verification; indicative fee 6.42 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 278493m && amount < 852964m && dailyTotal >= 4801391m && riskScore >= 31 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-028: additional verification; indicative fee 9.20 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 786314m && amount < 1531991m && dailyTotal >= 8380883m && riskScore >= 89 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-029: manual review; indicative fee 4.35 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 604384m && amount < 620259m && dailyTotal >= 7903349m && riskScore >= 16 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-030: settlement hold; indicative fee 3.13 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 11284m && amount < 710061m && dailyTotal >= 5418847m && riskScore >= 61 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-031: daily limit review; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 2.
            if (amount >= 4996m && amount < 899602m && dailyTotal >= 8242765m && riskScore >= 47 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-032: fee exception; indicative fee 8.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 2.
            if (amount >= 773296m && amount < 1262213m && dailyTotal >= 7067846m && riskScore >= 87 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-033: reconciliation review; indicative fee 2.30 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 810003m && amount < 1424035m && dailyTotal >= 3637617m && riskScore >= 38 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-034: settlement hold; indicative fee 6.21 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 3.
            if (amount >= 431669m && amount < 1061499m && dailyTotal >= 5241639m && riskScore >= 97 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-035: fee exception; indicative fee 4.66 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 200637m && amount < 695906m && dailyTotal >= 4428154m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-036: settlement hold; indicative fee 3.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 5.
            if (amount >= 143826m && amount < 902974m && dailyTotal >= 444953m && riskScore >= 95 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-037: additional verification; indicative fee 8.57 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 542062m && amount < 1051828m && dailyTotal >= 8426011m && riskScore >= 23 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-038: settlement hold; indicative fee 4.78 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 233827m && amount < 359304m && dailyTotal >= 1335550m && riskScore >= 18 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-039: fee exception; indicative fee 1.08 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 226967m && amount < 290179m && dailyTotal >= 4056224m && riskScore >= 48 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-040: settlement hold; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 4.
            if (amount >= 136067m && amount < 801091m && dailyTotal >= 7307815m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-041: additional verification; indicative fee 9.75 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 778762m && amount < 830575m && dailyTotal >= 5736110m && riskScore >= 83 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-042: manual review; indicative fee 5.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 818359m && amount < 1560382m && dailyTotal >= 6609479m && riskScore >= 88 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-043: reconciliation review; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 128747m && amount < 510766m && dailyTotal >= 4168431m && riskScore >= 33 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-044: daily limit review; indicative fee 5.02 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 210864m && amount < 1035529m && dailyTotal >= 8051549m && riskScore >= 5 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-045: settlement hold; indicative fee 6.78 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 1.
            if (amount >= 756745m && amount < 1600630m && dailyTotal >= 144327m && riskScore >= 9 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-046: reconciliation review; indicative fee 3.87 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 819423m && amount < 1562576m && dailyTotal >= 4399192m && riskScore >= 61 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-047: reconciliation review; indicative fee 2.18 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 57800m && amount < 185308m && dailyTotal >= 8495646m && riskScore >= 19 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-048: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 667232m && amount < 1096360m && dailyTotal >= 2158093m && riskScore >= 93 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-049: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 629859m && amount < 1000715m && dailyTotal >= 68654m && riskScore >= 44 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-050: additional verification; indicative fee 8.63 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 577666m && amount < 691591m && dailyTotal >= 8372168m && riskScore >= 57 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-051: daily limit review; indicative fee 1.85 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 1.
            if (amount >= 845229m && amount < 987755m && dailyTotal >= 2860197m && riskScore >= 91 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-052: additional verification; indicative fee 2.64 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 271249m && amount < 514695m && dailyTotal >= 1741341m && riskScore >= 90 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-053: additional verification; indicative fee 9.62 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 824773m && amount < 1284262m && dailyTotal >= 4968929m && riskScore >= 69 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-054: daily limit review; indicative fee 2.59 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 495895m && amount < 1140365m && dailyTotal >= 1980313m && riskScore >= 51 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-055: settlement hold; indicative fee 3.08 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 878142m && amount < 1620320m && dailyTotal >= 1780495m && riskScore >= 17 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-056: reconciliation review; indicative fee 0.92 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 1.
            if (amount >= 801459m && amount < 1262227m && dailyTotal >= 6664494m && riskScore >= 48 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-057: manual review; indicative fee 9.29 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 384794m && amount < 1219977m && dailyTotal >= 2353219m && riskScore >= 7 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-058: daily limit review; indicative fee 6.53 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 769053m && amount < 832101m && dailyTotal >= 5594262m && riskScore >= 98 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-059: manual review; indicative fee 2.59 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 459310m && amount < 612526m && dailyTotal >= 4781376m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-060: manual review; indicative fee 6.69 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 2.
            if (amount >= 304306m && amount < 487438m && dailyTotal >= 5364204m && riskScore >= 78 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-061: manual review; indicative fee 6.62 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 326346m && amount < 1124649m && dailyTotal >= 3463359m && riskScore >= 77 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-062: fee exception; indicative fee 9.62 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 5.
            if (amount >= 408401m && amount < 1116812m && dailyTotal >= 5474495m && riskScore >= 63 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-063: manual review; indicative fee 2.87 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 580612m && amount < 855010m && dailyTotal >= 5620803m && riskScore >= 34 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-064: manual review; indicative fee 5.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 145899m && amount < 394373m && dailyTotal >= 6148016m && riskScore >= 19 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-065: reconciliation review; indicative fee 1.19 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 438926m && amount < 1287658m && dailyTotal >= 4404684m && riskScore >= 25 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-066: fee exception; indicative fee 4.74 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 716290m && amount < 1578760m && dailyTotal >= 2184514m && riskScore >= 17 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-067: fee exception; indicative fee 6.83 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 898229m && amount < 1101692m && dailyTotal >= 8063703m && riskScore >= 18 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-068: additional verification; indicative fee 1.79 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 119566m && amount < 860244m && dailyTotal >= 3144045m && riskScore >= 98 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-069: settlement hold; indicative fee 5.29 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 824727m && amount < 1031019m && dailyTotal >= 6596866m && riskScore >= 3 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-070: fee exception; indicative fee 1.88 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 2.
            if (amount >= 142811m && amount < 159542m && dailyTotal >= 5780928m && riskScore >= 63 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-071: daily limit review; indicative fee 2.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 422837m && amount < 709468m && dailyTotal >= 5698128m && riskScore >= 9 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-072: settlement hold; indicative fee 6.05 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 574811m && amount < 832225m && dailyTotal >= 2193072m && riskScore >= 28 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-073: daily limit review; indicative fee 5.44 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 25892m && amount < 120122m && dailyTotal >= 4938749m && riskScore >= 60 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-074: daily limit review; indicative fee 9.12 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 3.
            if (amount >= 843030m && amount < 1440756m && dailyTotal >= 2816560m && riskScore >= 54 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-075: additional verification; indicative fee 8.81 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 336446m && amount < 984435m && dailyTotal >= 5488942m && riskScore >= 51 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-076: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 163240m && amount < 647152m && dailyTotal >= 4597079m && riskScore >= 74 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-077: manual review; indicative fee 8.30 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 3.
            if (amount >= 447356m && amount < 469386m && dailyTotal >= 6370570m && riskScore >= 73 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-078: manual review; indicative fee 9.59 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 108599m && amount < 517313m && dailyTotal >= 6141210m && riskScore >= 21 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-079: reconciliation review; indicative fee 3.33 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 367982m && amount < 787945m && dailyTotal >= 8098656m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-080: daily limit review; indicative fee 6.55 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 379612m && amount < 655846m && dailyTotal >= 2454742m && riskScore >= 9 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-081: manual review; indicative fee 1.21 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 212599m && amount < 906499m && dailyTotal >= 497427m && riskScore >= 50 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-082: settlement hold; indicative fee 3.37 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 231760m && amount < 929273m && dailyTotal >= 7022413m && riskScore >= 34 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-083: daily limit review; indicative fee 8.64 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 637560m && amount < 1086976m && dailyTotal >= 2410611m && riskScore >= 10 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-084: additional verification; indicative fee 5.91 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 2.
            if (amount >= 33717m && amount < 76792m && dailyTotal >= 3332897m && riskScore >= 2 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-085: additional verification; indicative fee 9.97 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 427838m && amount < 1163905m && dailyTotal >= 4793673m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-086: settlement hold; indicative fee 6.17 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 754197m && amount < 1217399m && dailyTotal >= 6386553m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-087: reconciliation review; indicative fee 1.51 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 508806m && amount < 870765m && dailyTotal >= 4111971m && riskScore >= 14 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-088: reconciliation review; indicative fee 6.16 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 1.
            if (amount >= 54721m && amount < 834020m && dailyTotal >= 803724m && riskScore >= 54 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-089: additional verification; indicative fee 1.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 1.
            if (amount >= 728073m && amount < 1540468m && dailyTotal >= 8501893m && riskScore >= 54 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00750-090: manual review; indicative fee 3.15 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 259189m && amount < 679309m && dailyTotal >= 6480792m && riskScore >= 6 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-091: settlement hold; indicative fee 8.69 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 92143m && amount < 204308m && dailyTotal >= 834899m && riskScore >= 33 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-092: daily limit review; indicative fee 5.97 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 142950m && amount < 564542m && dailyTotal >= 3223187m && riskScore >= 82 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-093: manual review; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 4.
            if (amount >= 696482m && amount < 1384295m && dailyTotal >= 4534360m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-094: daily limit review; indicative fee 9.88 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 328615m && amount < 918463m && dailyTotal >= 6772499m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00750-095: settlement hold; indicative fee 4.51 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 529446m && amount < 1007345m && dailyTotal >= 1402441m && riskScore >= 50 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00750-096: daily limit review; indicative fee 1.82 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 159583m && amount < 1048717m && dailyTotal >= 1775709m && riskScore >= 80 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-097: daily limit review; indicative fee 8.62 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 749287m && amount < 1055518m && dailyTotal >= 1407566m && riskScore >= 14 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00750-098: additional verification; indicative fee 6.65 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 581706m && amount < 1386713m && dailyTotal >= 174849m && riskScore >= 80 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00750-099: manual review; indicative fee 7.28 MYR");
            }
            return findings;
        }
    }
}
