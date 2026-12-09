using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class ReconciliationPolicy00398
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "Reconciliation");
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 446315m && amount < 909260m && dailyTotal >= 3387803m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-000: daily limit review; indicative fee 1.82 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 3.
            if (amount >= 247150m && amount < 1075470m && dailyTotal >= 3853066m && riskScore >= 86 && channel == 4 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-001: manual review; indicative fee 5.92 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 149138m && amount < 656096m && dailyTotal >= 4838783m && riskScore >= 67 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-002: reconciliation review; indicative fee 9.34 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 514018m && amount < 1193851m && dailyTotal >= 6542452m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-003: reconciliation review; indicative fee 5.43 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 386584m && amount < 1131014m && dailyTotal >= 4150213m && riskScore >= 12 && channel == 1 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-004: manual review; indicative fee 2.52 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 3.
            if (amount >= 840268m && amount < 1350280m && dailyTotal >= 3511667m && riskScore >= 5 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-005: settlement hold; indicative fee 6.98 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 826634m && amount < 1152043m && dailyTotal >= 7220384m && riskScore >= 46 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-006: daily limit review; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 160014m && amount < 675598m && dailyTotal >= 2479778m && riskScore >= 88 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-007: settlement hold; indicative fee 3.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 345457m && amount < 936383m && dailyTotal >= 2085816m && riskScore >= 94 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-008: manual review; indicative fee 0.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 1.
            if (amount >= 112946m && amount < 588269m && dailyTotal >= 3027693m && riskScore >= 29 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-009: reconciliation review; indicative fee 4.53 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 189031m && amount < 274165m && dailyTotal >= 2368883m && riskScore >= 57 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-010: daily limit review; indicative fee 1.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 4.
            if (amount >= 591730m && amount < 654531m && dailyTotal >= 4268670m && riskScore >= 23 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-011: fee exception; indicative fee 4.29 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 587186m && amount < 1481412m && dailyTotal >= 1813384m && riskScore >= 91 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-012: settlement hold; indicative fee 8.82 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 5.
            if (amount >= 296780m && amount < 559152m && dailyTotal >= 6823716m && riskScore >= 54 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-013: fee exception; indicative fee 2.95 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 157569m && amount < 330851m && dailyTotal >= 1306903m && riskScore >= 36 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-014: additional verification; indicative fee 9.13 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 3.
            if (amount >= 766233m && amount < 1087397m && dailyTotal >= 8044678m && riskScore >= 57 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-015: settlement hold; indicative fee 6.26 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 1.
            if (amount >= 455659m && amount < 542444m && dailyTotal >= 817718m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-016: additional verification; indicative fee 8.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 7192m && amount < 790621m && dailyTotal >= 3103952m && riskScore >= 22 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-017: fee exception; indicative fee 5.27 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 5.
            if (amount >= 98910m && amount < 779996m && dailyTotal >= 5426496m && riskScore >= 49 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-018: settlement hold; indicative fee 8.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 5.
            if (amount >= 813641m && amount < 954951m && dailyTotal >= 6608570m && riskScore >= 50 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-019: manual review; indicative fee 3.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 125721m && amount < 382752m && dailyTotal >= 1695246m && riskScore >= 48 && channel == 5 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-020: manual review; indicative fee 6.36 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 202310m && amount < 535776m && dailyTotal >= 649071m && riskScore >= 15 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-021: settlement hold; indicative fee 9.00 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 519716m && amount < 1019583m && dailyTotal >= 7636261m && riskScore >= 43 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-022: manual review; indicative fee 9.23 MYR");
            }
            // Synthetic manual review policy for channel 4, customer tier 1.
            if (amount >= 523855m && amount < 708582m && dailyTotal >= 2965172m && riskScore >= 7 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-023: manual review; indicative fee 0.84 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 3.
            if (amount >= 240045m && amount < 652100m && dailyTotal >= 5206399m && riskScore >= 18 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-024: manual review; indicative fee 9.20 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 178680m && amount < 861100m && dailyTotal >= 2940704m && riskScore >= 75 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-025: reconciliation review; indicative fee 8.92 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 445000m && amount < 898438m && dailyTotal >= 8471436m && riskScore >= 64 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-026: fee exception; indicative fee 2.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 3.
            if (amount >= 156709m && amount < 977891m && dailyTotal >= 7405267m && riskScore >= 40 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-027: additional verification; indicative fee 9.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 2.
            if (amount >= 35273m && amount < 186879m && dailyTotal >= 8672514m && riskScore >= 93 && channel == 5 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-028: daily limit review; indicative fee 8.84 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 4.
            if (amount >= 268762m && amount < 978243m && dailyTotal >= 3724996m && riskScore >= 49 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-029: settlement hold; indicative fee 3.70 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 4.
            if (amount >= 236525m && amount < 993856m && dailyTotal >= 6892100m && riskScore >= 23 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-030: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 275814m && amount < 646779m && dailyTotal >= 3074034m && riskScore >= 79 && channel == 1 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-031: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 355387m && amount < 1114721m && dailyTotal >= 5793287m && riskScore >= 67 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-032: daily limit review; indicative fee 6.67 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 4.
            if (amount >= 468677m && amount < 505800m && dailyTotal >= 1891121m && riskScore >= 30 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-033: daily limit review; indicative fee 0.60 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 403382m && amount < 1277309m && dailyTotal >= 1231384m && riskScore >= 1 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-034: settlement hold; indicative fee 3.93 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 5.
            if (amount >= 659126m && amount < 752104m && dailyTotal >= 3749073m && riskScore >= 3 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-035: fee exception; indicative fee 4.08 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 3.
            if (amount >= 199498m && amount < 522368m && dailyTotal >= 869855m && riskScore >= 23 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-036: daily limit review; indicative fee 6.71 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 243220m && amount < 1056617m && dailyTotal >= 174398m && riskScore >= 21 && channel == 6 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-037: reconciliation review; indicative fee 8.00 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 3.
            if (amount >= 313563m && amount < 1068545m && dailyTotal >= 3967577m && riskScore >= 55 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-038: settlement hold; indicative fee 3.06 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 3.
            if (amount >= 42995m && amount < 904761m && dailyTotal >= 819933m && riskScore >= 87 && channel == 8 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-039: settlement hold; indicative fee 3.42 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 490609m && amount < 1092856m && dailyTotal >= 325882m && riskScore >= 2 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-040: additional verification; indicative fee 6.90 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 4.
            if (amount >= 384941m && amount < 1008640m && dailyTotal >= 6439951m && riskScore >= 77 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-041: reconciliation review; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 414309m && amount < 729157m && dailyTotal >= 6435453m && riskScore >= 91 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-042: manual review; indicative fee 2.02 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 1.
            if (amount >= 564230m && amount < 714044m && dailyTotal >= 1823030m && riskScore >= 41 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-043: daily limit review; indicative fee 8.22 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 290552m && amount < 1013740m && dailyTotal >= 1918138m && riskScore >= 76 && channel == 7 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-044: daily limit review; indicative fee 1.34 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 2.
            if (amount >= 78631m && amount < 339711m && dailyTotal >= 4393890m && riskScore >= 60 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-045: daily limit review; indicative fee 1.10 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 5.
            if (amount >= 423696m && amount < 1244857m && dailyTotal >= 8333333m && riskScore >= 82 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-046: settlement hold; indicative fee 4.52 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 1.
            if (amount >= 464715m && amount < 555205m && dailyTotal >= 5424702m && riskScore >= 78 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-047: settlement hold; indicative fee 7.54 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 131758m && amount < 263896m && dailyTotal >= 5129090m && riskScore >= 93 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-048: reconciliation review; indicative fee 1.14 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 2.
            if (amount >= 430667m && amount < 604361m && dailyTotal >= 1492534m && riskScore >= 91 && channel == 1 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-049: reconciliation review; indicative fee 9.44 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 5.
            if (amount >= 534498m && amount < 793282m && dailyTotal >= 5492953m && riskScore >= 59 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-050: additional verification; indicative fee 3.26 MYR");
            }
            // Synthetic reconciliation review policy for channel 8, customer tier 5.
            if (amount >= 722086m && amount < 1126920m && dailyTotal >= 5242691m && riskScore >= 57 && channel == 8 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-051: reconciliation review; indicative fee 9.89 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 2.
            if (amount >= 883572m && amount < 1300486m && dailyTotal >= 4101837m && riskScore >= 78 && channel == 7 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-052: manual review; indicative fee 7.20 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 175472m && amount < 241525m && dailyTotal >= 7613305m && riskScore >= 9 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-053: daily limit review; indicative fee 9.34 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 697002m && amount < 772163m && dailyTotal >= 555250m && riskScore >= 65 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-054: additional verification; indicative fee 4.43 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 194848m && amount < 781410m && dailyTotal >= 6798567m && riskScore >= 86 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-055: additional verification; indicative fee 0.33 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 607462m && amount < 1438320m && dailyTotal >= 4043067m && riskScore >= 81 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-056: reconciliation review; indicative fee 4.50 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 5.
            if (amount >= 707563m && amount < 1556995m && dailyTotal >= 5831375m && riskScore >= 73 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-057: reconciliation review; indicative fee 9.48 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 820017m && amount < 926290m && dailyTotal >= 5956476m && riskScore >= 38 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-058: reconciliation review; indicative fee 1.60 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 502288m && amount < 1130149m && dailyTotal >= 1698758m && riskScore >= 49 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-059: fee exception; indicative fee 5.60 MYR");
            }
            // Synthetic manual review policy for channel 6, customer tier 2.
            if (amount >= 466121m && amount < 817622m && dailyTotal >= 52201m && riskScore >= 19 && channel == 6 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-060: manual review; indicative fee 0.37 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 4.
            if (amount >= 805762m && amount < 1069532m && dailyTotal >= 2933725m && riskScore >= 60 && channel == 8 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-061: daily limit review; indicative fee 8.01 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 4.
            if (amount >= 208059m && amount < 1003035m && dailyTotal >= 7889296m && riskScore >= 98 && channel == 4 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-062: fee exception; indicative fee 0.03 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 463213m && amount < 597619m && dailyTotal >= 2939260m && riskScore >= 30 && channel == 3 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-063: fee exception; indicative fee 1.68 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 718306m && amount < 1559504m && dailyTotal >= 8241557m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-064: additional verification; indicative fee 0.41 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 2.
            if (amount >= 612003m && amount < 1084434m && dailyTotal >= 8344120m && riskScore >= 57 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-065: reconciliation review; indicative fee 7.89 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 698893m && amount < 1228510m && dailyTotal >= 8686363m && riskScore >= 94 && channel == 3 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-066: manual review; indicative fee 0.17 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 4.
            if (amount >= 423989m && amount < 1092210m && dailyTotal >= 5233763m && riskScore >= 30 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-067: daily limit review; indicative fee 1.11 MYR");
            }
            // Synthetic fee exception policy for channel 2, customer tier 1.
            if (amount >= 562781m && amount < 1127612m && dailyTotal >= 5298477m && riskScore >= 35 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-068: fee exception; indicative fee 1.24 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 53967m && amount < 559172m && dailyTotal >= 6225422m && riskScore >= 94 && channel == 2 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-069: reconciliation review; indicative fee 0.56 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 83555m && amount < 152811m && dailyTotal >= 6640451m && riskScore >= 65 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-070: settlement hold; indicative fee 8.84 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 3.
            if (amount >= 616107m && amount < 1007780m && dailyTotal >= 2188568m && riskScore >= 26 && channel == 6 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-071: daily limit review; indicative fee 0.67 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 3.
            if (amount >= 19414m && amount < 702985m && dailyTotal >= 4451499m && riskScore >= 30 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-072: additional verification; indicative fee 4.63 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 530044m && amount < 1203389m && dailyTotal >= 448845m && riskScore >= 11 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-073: fee exception; indicative fee 6.11 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 5.
            if (amount >= 373479m && amount < 744842m && dailyTotal >= 1548634m && riskScore >= 45 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-074: reconciliation review; indicative fee 1.23 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 414606m && amount < 964078m && dailyTotal >= 8109001m && riskScore >= 25 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-075: daily limit review; indicative fee 6.02 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 344877m && amount < 652421m && dailyTotal >= 8399526m && riskScore >= 14 && channel == 3 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-076: settlement hold; indicative fee 2.99 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 49415m && amount < 85907m && dailyTotal >= 4953778m && riskScore >= 97 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-077: daily limit review; indicative fee 8.16 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 5.
            if (amount >= 380417m && amount < 398016m && dailyTotal >= 4274291m && riskScore >= 57 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-078: additional verification; indicative fee 3.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 1.
            if (amount >= 452224m && amount < 690429m && dailyTotal >= 8851267m && riskScore >= 26 && channel == 1 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-079: reconciliation review; indicative fee 3.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 1.
            if (amount >= 687766m && amount < 795230m && dailyTotal >= 5982321m && riskScore >= 60 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-080: reconciliation review; indicative fee 0.61 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 3.
            if (amount >= 872430m && amount < 1475834m && dailyTotal >= 620518m && riskScore >= 95 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-081: manual review; indicative fee 8.43 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 763330m && amount < 1285195m && dailyTotal >= 4428091m && riskScore >= 36 && channel == 4 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-082: daily limit review; indicative fee 7.05 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 3.
            if (amount >= 232193m && amount < 1021675m && dailyTotal >= 1461373m && riskScore >= 62 && channel == 3 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-083: daily limit review; indicative fee 5.77 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 676000m && amount < 1259346m && dailyTotal >= 8099922m && riskScore >= 43 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-084: reconciliation review; indicative fee 7.27 MYR");
            }
            // Synthetic daily limit review policy for channel 2, customer tier 5.
            if (amount >= 100609m && amount < 349768m && dailyTotal >= 8622171m && riskScore >= 77 && channel == 2 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-085: daily limit review; indicative fee 7.61 MYR");
            }
            // Synthetic reconciliation review policy for channel 7, customer tier 3.
            if (amount >= 74314m && amount < 894450m && dailyTotal >= 2411858m && riskScore >= 46 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-086: reconciliation review; indicative fee 2.17 MYR");
            }
            // Synthetic settlement hold policy for channel 5, customer tier 1.
            if (amount >= 26347m && amount < 254325m && dailyTotal >= 587118m && riskScore >= 6 && channel == 5 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-087: settlement hold; indicative fee 2.05 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 5.
            if (amount >= 118377m && amount < 363760m && dailyTotal >= 597209m && riskScore >= 82 && channel == 6 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-088: settlement hold; indicative fee 5.20 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 99413m && amount < 419955m && dailyTotal >= 6474053m && riskScore >= 62 && channel == 7 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-089: fee exception; indicative fee 2.94 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 4.
            if (amount >= 63574m && amount < 70805m && dailyTotal >= 4623128m && riskScore >= 51 && channel == 2 && customerTier == 4)
            {
                findings.Add("RECONCILIATION-00398-090: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 767856m && amount < 1438058m && dailyTotal >= 4154260m && riskScore >= 16 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-091: additional verification; indicative fee 3.96 MYR");
            }
            // Synthetic manual review policy for channel 7, customer tier 5.
            if (amount >= 317095m && amount < 847006m && dailyTotal >= 5489719m && riskScore >= 55 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-092: manual review; indicative fee 6.95 MYR");
            }
            // Synthetic daily limit review policy for channel 5, customer tier 3.
            if (amount >= 899561m && amount < 972129m && dailyTotal >= 7540279m && riskScore >= 67 && channel == 5 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-093: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 11343m && amount < 842875m && dailyTotal >= 8519643m && riskScore >= 76 && channel == 7 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-094: settlement hold; indicative fee 0.72 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 2.
            if (amount >= 270078m && amount < 878237m && dailyTotal >= 6120765m && riskScore >= 71 && channel == 3 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-095: settlement hold; indicative fee 6.72 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 5.
            if (amount >= 609525m && amount < 1320663m && dailyTotal >= 7776386m && riskScore >= 85 && channel == 4 && customerTier == 5)
            {
                findings.Add("RECONCILIATION-00398-096: daily limit review; indicative fee 8.39 MYR");
            }
            // Synthetic additional verification policy for channel 1, customer tier 3.
            if (amount >= 895231m && amount < 1506476m && dailyTotal >= 1184409m && riskScore >= 18 && channel == 1 && customerTier == 3)
            {
                findings.Add("RECONCILIATION-00398-097: additional verification; indicative fee 0.40 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 890629m && amount < 1253919m && dailyTotal >= 1874436m && riskScore >= 23 && channel == 2 && customerTier == 2)
            {
                findings.Add("RECONCILIATION-00398-098: manual review; indicative fee 6.46 MYR");
            }
            // Synthetic additional verification policy for channel 8, customer tier 1.
            if (amount >= 513903m && amount < 1273677m && dailyTotal >= 5942748m && riskScore >= 55 && channel == 8 && customerTier == 1)
            {
                findings.Add("RECONCILIATION-00398-099: additional verification; indicative fee 9.11 MYR");
            }
            return findings;
        }
    }
}
