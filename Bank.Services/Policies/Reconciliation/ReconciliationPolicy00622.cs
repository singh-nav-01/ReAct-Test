using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00622
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic manual review policy for channel 6, customer tier 3.
            if (amount >= 293839m && amount < 926689m && dailyTotal >= 1110814m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-000: manual review; indicative fee 4.33 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 689810m && amount < 1014556m && dailyTotal >= 1239630m && riskScore >= 23 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-001: settlement hold; indicative fee 8.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 804026m && amount < 1088243m && dailyTotal >= 3369681m && riskScore >= 63 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-002: reconciliation review; indicative fee 9.26 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 114733m && amount < 117693m && dailyTotal >= 4556329m && riskScore >= 20 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-003: daily limit review; indicative fee 8.24 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 1.
            if (amount >= 128520m && amount < 366996m && dailyTotal >= 2667100m && riskScore >= 81 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-004: additional verification; indicative fee 1.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 114667m && amount < 763217m && dailyTotal >= 438163m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-005: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 152655m && amount < 442901m && dailyTotal >= 8108574m && riskScore >= 65 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-006: fee exception; indicative fee 9.57 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 2.
            if (amount >= 475007m && amount < 678912m && dailyTotal >= 7619836m && riskScore >= 53 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-007: fee exception; indicative fee 5.78 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 725069m && amount < 1396381m && dailyTotal >= 2962275m && riskScore >= 28 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-008: daily limit review; indicative fee 1.21 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 659810m && amount < 737980m && dailyTotal >= 3883992m && riskScore >= 95 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-009: daily limit review; indicative fee 7.11 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 123539m && amount < 974229m && dailyTotal >= 4413590m && riskScore >= 65 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-010: additional verification; indicative fee 8.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 837717m && amount < 1233372m && dailyTotal >= 6258989m && riskScore >= 13 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-011: reconciliation review; indicative fee 1.48 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 594356m && amount < 1023917m && dailyTotal >= 2570035m && riskScore >= 49 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-012: settlement hold; indicative fee 0.17 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 1.
            if (amount >= 750546m && amount < 1463619m && dailyTotal >= 5641874m && riskScore >= 57 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-013: fee exception; indicative fee 9.30 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 2.
            if (amount >= 267336m && amount < 324402m && dailyTotal >= 7036633m && riskScore >= 76 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-014: settlement hold; indicative fee 9.23 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 69198m && amount < 467138m && dailyTotal >= 3576306m && riskScore >= 83 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-015: settlement hold; indicative fee 3.29 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 616251m && amount < 1275681m && dailyTotal >= 7538778m && riskScore >= 79 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-016: additional verification; indicative fee 8.22 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 3.
            if (amount >= 522151m && amount < 1311188m && dailyTotal >= 2013431m && riskScore >= 69 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-017: fee exception; indicative fee 1.21 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 3.
            if (amount >= 618189m && amount < 1089694m && dailyTotal >= 3226536m && riskScore >= 53 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-018: fee exception; indicative fee 4.83 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 3.
            if (amount >= 110348m && amount < 132049m && dailyTotal >= 3239239m && riskScore >= 2 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-019: additional verification; indicative fee 7.14 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 871645m && amount < 1166943m && dailyTotal >= 3408135m && riskScore >= 68 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-020: manual review; indicative fee 4.22 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 216303m && amount < 397890m && dailyTotal >= 7191428m && riskScore >= 89 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-021: additional verification; indicative fee 7.83 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 843688m && amount < 1127920m && dailyTotal >= 8551998m && riskScore >= 98 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-022: reconciliation review; indicative fee 1.75 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 668720m && amount < 1397982m && dailyTotal >= 5814426m && riskScore >= 76 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-023: fee exception; indicative fee 5.26 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 2.
            if (amount >= 364908m && amount < 729359m && dailyTotal >= 1046785m && riskScore >= 43 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-024: fee exception; indicative fee 2.35 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 163177m && amount < 599828m && dailyTotal >= 3181918m && riskScore >= 31 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-025: daily limit review; indicative fee 2.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 2.
            if (amount >= 367956m && amount < 416467m && dailyTotal >= 7797920m && riskScore >= 1 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-026: settlement hold; indicative fee 7.08 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 1.
            if (amount >= 16472m && amount < 191296m && dailyTotal >= 3125238m && riskScore >= 45 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-027: manual review; indicative fee 9.43 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 5.
            if (amount >= 584903m && amount < 820021m && dailyTotal >= 8840881m && riskScore >= 58 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-028: settlement hold; indicative fee 8.20 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 414140m && amount < 928051m && dailyTotal >= 7607569m && riskScore >= 99 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-029: daily limit review; indicative fee 5.04 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 544096m && amount < 874767m && dailyTotal >= 5001153m && riskScore >= 25 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-030: reconciliation review; indicative fee 5.51 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 58799m && amount < 415588m && dailyTotal >= 5769441m && riskScore >= 56 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-031: manual review; indicative fee 3.38 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 4.
            if (amount >= 431657m && amount < 984331m && dailyTotal >= 5511928m && riskScore >= 93 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-032: fee exception; indicative fee 9.15 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 4.
            if (amount >= 163330m && amount < 730343m && dailyTotal >= 7304937m && riskScore >= 18 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-033: additional verification; indicative fee 7.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 808549m && amount < 826110m && dailyTotal >= 6353347m && riskScore >= 67 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-034: reconciliation review; indicative fee 5.90 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 1.
            if (amount >= 465830m && amount < 745183m && dailyTotal >= 2420875m && riskScore >= 34 && channel == 7 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-035: manual review; indicative fee 1.97 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 2.
            if (amount >= 380581m && amount < 642192m && dailyTotal >= 4447341m && riskScore >= 21 && channel == 4 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-036: daily limit review; indicative fee 3.73 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 201689m && amount < 560372m && dailyTotal >= 5234178m && riskScore >= 72 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-037: settlement hold; indicative fee 8.88 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 95686m && amount < 653042m && dailyTotal >= 2598789m && riskScore >= 3 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-038: daily limit review; indicative fee 0.41 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 66123m && amount < 202943m && dailyTotal >= 1598480m && riskScore >= 99 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-039: daily limit review; indicative fee 8.88 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 204103m && amount < 1023051m && dailyTotal >= 2549838m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-040: reconciliation review; indicative fee 4.13 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 219067m && amount < 746230m && dailyTotal >= 1404577m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-041: reconciliation review; indicative fee 9.35 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 3.
            if (amount >= 459050m && amount < 919155m && dailyTotal >= 2972356m && riskScore >= 65 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-042: reconciliation review; indicative fee 6.02 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 586107m && amount < 1166670m && dailyTotal >= 628215m && riskScore >= 42 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-043: reconciliation review; indicative fee 0.95 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 55381m && amount < 205456m && dailyTotal >= 846977m && riskScore >= 39 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-044: daily limit review; indicative fee 5.94 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 317532m && amount < 483569m && dailyTotal >= 4420914m && riskScore >= 25 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-045: settlement hold; indicative fee 8.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 420517m && amount < 573449m && dailyTotal >= 1513641m && riskScore >= 58 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-046: reconciliation review; indicative fee 4.12 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 637805m && amount < 1135392m && dailyTotal >= 7307102m && riskScore >= 30 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-047: manual review; indicative fee 2.37 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 233024m && amount < 755028m && dailyTotal >= 7471948m && riskScore >= 43 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-048: fee exception; indicative fee 4.04 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 2.
            if (amount >= 323335m && amount < 1106911m && dailyTotal >= 8161691m && riskScore >= 36 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-049: daily limit review; indicative fee 0.72 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 1.
            if (amount >= 195108m && amount < 243336m && dailyTotal >= 4585102m && riskScore >= 76 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-050: daily limit review; indicative fee 3.15 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 713907m && amount < 793233m && dailyTotal >= 8747297m && riskScore >= 32 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-051: reconciliation review; indicative fee 7.81 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 894431m && amount < 1332747m && dailyTotal >= 8546864m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-052: reconciliation review; indicative fee 0.50 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 529033m && amount < 779056m && dailyTotal >= 4920155m && riskScore >= 33 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-053: fee exception; indicative fee 8.42 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 2.
            if (amount >= 477612m && amount < 1126263m && dailyTotal >= 612117m && riskScore >= 90 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-054: reconciliation review; indicative fee 3.67 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 5.
            if (amount >= 728804m && amount < 1526227m && dailyTotal >= 5254052m && riskScore >= 81 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-055: additional verification; indicative fee 1.21 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 854389m && amount < 1688822m && dailyTotal >= 5917805m && riskScore >= 69 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-056: additional verification; indicative fee 0.66 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 5.
            if (amount >= 584234m && amount < 1109375m && dailyTotal >= 318693m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-057: daily limit review; indicative fee 8.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 524036m && amount < 730902m && dailyTotal >= 3801202m && riskScore >= 49 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-058: daily limit review; indicative fee 6.65 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 368256m && amount < 1160852m && dailyTotal >= 4057006m && riskScore >= 37 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-059: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 777077m && amount < 1288555m && dailyTotal >= 6905969m && riskScore >= 30 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-060: fee exception; indicative fee 4.16 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 186618m && amount < 402887m && dailyTotal >= 4409026m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-061: daily limit review; indicative fee 9.37 MYR");
            }
            // Synthetic fee exception policy for channel 5, customer tier 1.
            if (amount >= 656467m && amount < 1145291m && dailyTotal >= 3562846m && riskScore >= 57 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-062: fee exception; indicative fee 3.73 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 680271m && amount < 1219473m && dailyTotal >= 5495094m && riskScore >= 84 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-063: daily limit review; indicative fee 1.99 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 688459m && amount < 781469m && dailyTotal >= 1815006m && riskScore >= 93 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-064: additional verification; indicative fee 1.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 432545m && amount < 1187585m && dailyTotal >= 7664011m && riskScore >= 62 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-065: reconciliation review; indicative fee 8.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 735184m && amount < 922001m && dailyTotal >= 4141531m && riskScore >= 35 && channel == 8 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-066: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 1.
            if (amount >= 375493m && amount < 1128986m && dailyTotal >= 2102238m && riskScore >= 89 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-067: reconciliation review; indicative fee 4.09 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 36258m && amount < 815297m && dailyTotal >= 5736560m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-068: settlement hold; indicative fee 1.15 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 401422m && amount < 522926m && dailyTotal >= 5066138m && riskScore >= 56 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-069: additional verification; indicative fee 4.57 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 425705m && amount < 594637m && dailyTotal >= 1420638m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-070: reconciliation review; indicative fee 4.99 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 218959m && amount < 414833m && dailyTotal >= 1775846m && riskScore >= 53 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-071: daily limit review; indicative fee 8.52 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 296366m && amount < 908010m && dailyTotal >= 4697762m && riskScore >= 33 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-072: daily limit review; indicative fee 8.77 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 568058m && amount < 1067824m && dailyTotal >= 3724728m && riskScore >= 52 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-073: manual review; indicative fee 4.62 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 474369m && amount < 476603m && dailyTotal >= 6461700m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-074: additional verification; indicative fee 7.81 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 530399m && amount < 1404615m && dailyTotal >= 2838338m && riskScore >= 26 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-075: settlement hold; indicative fee 7.14 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 4.
            if (amount >= 762578m && amount < 1314753m && dailyTotal >= 7979772m && riskScore >= 83 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-076: additional verification; indicative fee 2.46 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 5.
            if (amount >= 651415m && amount < 1265207m && dailyTotal >= 976600m && riskScore >= 85 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-077: fee exception; indicative fee 9.22 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 1.
            if (amount >= 380445m && amount < 405753m && dailyTotal >= 456011m && riskScore >= 55 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-078: settlement hold; indicative fee 6.18 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 1.
            if (amount >= 875155m && amount < 1539389m && dailyTotal >= 6622277m && riskScore >= 33 && channel == 6 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-079: additional verification; indicative fee 3.51 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 5.
            if (amount >= 538746m && amount < 1203247m && dailyTotal >= 1526225m && riskScore >= 35 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-080: fee exception; indicative fee 4.55 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 70850m && amount < 351163m && dailyTotal >= 3614603m && riskScore >= 97 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-081: daily limit review; indicative fee 3.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 3.
            if (amount >= 840886m && amount < 1199203m && dailyTotal >= 7687471m && riskScore >= 91 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-082: reconciliation review; indicative fee 7.69 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 435512m && amount < 459377m && dailyTotal >= 6057217m && riskScore >= 42 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-083: manual review; indicative fee 7.44 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 874644m && amount < 1251714m && dailyTotal >= 8790300m && riskScore >= 50 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-084: fee exception; indicative fee 0.27 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 204912m && amount < 648872m && dailyTotal >= 3494560m && riskScore >= 70 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-085: daily limit review; indicative fee 4.62 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 2.
            if (amount >= 189315m && amount < 914774m && dailyTotal >= 1418475m && riskScore >= 50 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-086: daily limit review; indicative fee 8.60 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 674060m && amount < 1475568m && dailyTotal >= 5681306m && riskScore >= 12 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-087: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 9269m && amount < 191178m && dailyTotal >= 2412051m && riskScore >= 84 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-088: manual review; indicative fee 7.21 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 419082m && amount < 1196408m && dailyTotal >= 4695774m && riskScore >= 93 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-089: additional verification; indicative fee 8.44 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 4.
            if (amount >= 350867m && amount < 645640m && dailyTotal >= 7013009m && riskScore >= 67 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00622-090: manual review; indicative fee 0.11 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 520036m && amount < 637231m && dailyTotal >= 7310320m && riskScore >= 23 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-091: additional verification; indicative fee 4.58 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 138776m && amount < 140738m && dailyTotal >= 2529399m && riskScore >= 77 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-092: manual review; indicative fee 4.50 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 3.
            if (amount >= 75172m && amount < 928843m && dailyTotal >= 4379725m && riskScore >= 78 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-093: fee exception; indicative fee 3.15 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 625730m && amount < 626331m && dailyTotal >= 3611919m && riskScore >= 4 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-094: manual review; indicative fee 6.29 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 419698m && amount < 1008848m && dailyTotal >= 1191432m && riskScore >= 59 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00622-095: additional verification; indicative fee 3.25 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 2.
            if (amount >= 772810m && amount < 1495734m && dailyTotal >= 4537086m && riskScore >= 63 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00622-096: fee exception; indicative fee 5.16 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 194533m && amount < 528093m && dailyTotal >= 5152330m && riskScore >= 68 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-097: settlement hold; indicative fee 8.66 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 334628m && amount < 1232249m && dailyTotal >= 4686059m && riskScore >= 27 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00622-098: manual review; indicative fee 9.83 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 3.
            if (amount >= 8749m && amount < 478396m && dailyTotal >= 3847304m && riskScore >= 27 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00622-099: daily limit review; indicative fee 7.91 MYR");
            }
            return findings;
        }
    }
}
