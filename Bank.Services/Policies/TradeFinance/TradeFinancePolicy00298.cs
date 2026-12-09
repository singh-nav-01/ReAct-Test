using System;
using System.Collections;
using System.Runtime.Remoting.Messaging;
namespace Bank.Services.Policies
{
    public sealed class TradeFinancePolicy00298
    {
        public ArrayList Evaluate(decimal amount, decimal dailyTotal, int riskScore, int channel, int customerTier)
        {
            ArrayList findings = new ArrayList();
            CallContext.LogicalSetData("BankPolicyArea", "TradeFinance");
            // Synthetic manual review policy for channel 6, customer tier 4.
            if (amount >= 330241m && amount < 450932m && dailyTotal >= 8239959m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-000: manual review; indicative fee 0.37 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 3.
            if (amount >= 845534m && amount < 1477497m && dailyTotal >= 4069796m && riskScore >= 93 && channel == 6 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-001: reconciliation review; indicative fee 0.46 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 874260m && amount < 1072339m && dailyTotal >= 5281066m && riskScore >= 12 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-002: additional verification; indicative fee 7.13 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 5.
            if (amount >= 721513m && amount < 1275507m && dailyTotal >= 4066642m && riskScore >= 31 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-003: settlement hold; indicative fee 5.56 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 2.
            if (amount >= 866668m && amount < 1729656m && dailyTotal >= 5094936m && riskScore >= 18 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-004: manual review; indicative fee 9.05 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 289495m && amount < 1037797m && dailyTotal >= 1724464m && riskScore >= 54 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-005: reconciliation review; indicative fee 6.30 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 5.
            if (amount >= 247213m && amount < 569180m && dailyTotal >= 6706434m && riskScore >= 20 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-006: manual review; indicative fee 3.43 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 807929m && amount < 984737m && dailyTotal >= 2847848m && riskScore >= 76 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-007: fee exception; indicative fee 2.71 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 5.
            if (amount >= 670702m && amount < 678963m && dailyTotal >= 4889599m && riskScore >= 26 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-008: settlement hold; indicative fee 9.51 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 174049m && amount < 650235m && dailyTotal >= 940035m && riskScore >= 38 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-009: daily limit review; indicative fee 4.96 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 502552m && amount < 1118224m && dailyTotal >= 79902m && riskScore >= 89 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-010: fee exception; indicative fee 0.08 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 4.
            if (amount >= 598844m && amount < 953247m && dailyTotal >= 4031926m && riskScore >= 17 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-011: fee exception; indicative fee 1.33 MYR");
            }
            // Synthetic settlement hold policy for channel 6, customer tier 4.
            if (amount >= 557949m && amount < 1115710m && dailyTotal >= 3260650m && riskScore >= 31 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-012: settlement hold; indicative fee 9.85 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 5.
            if (amount >= 826272m && amount < 1655388m && dailyTotal >= 54392m && riskScore >= 76 && channel == 6 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-013: fee exception; indicative fee 0.34 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 474239m && amount < 1268410m && dailyTotal >= 2923694m && riskScore >= 34 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-014: settlement hold; indicative fee 9.17 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 5.
            if (amount >= 762911m && amount < 1191381m && dailyTotal >= 1679133m && riskScore >= 53 && channel == 7 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-015: daily limit review; indicative fee 4.91 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 2.
            if (amount >= 515350m && amount < 1035595m && dailyTotal >= 7917653m && riskScore >= 14 && channel == 5 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-016: reconciliation review; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 3.
            if (amount >= 96917m && amount < 884357m && dailyTotal >= 1189339m && riskScore >= 64 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-017: settlement hold; indicative fee 0.85 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 2.
            if (amount >= 845417m && amount < 955848m && dailyTotal >= 1230700m && riskScore >= 85 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-018: manual review; indicative fee 0.77 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 106606m && amount < 813183m && dailyTotal >= 7772587m && riskScore >= 43 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-019: additional verification; indicative fee 1.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 2.
            if (amount >= 550232m && amount < 579077m && dailyTotal >= 6465275m && riskScore >= 44 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-020: reconciliation review; indicative fee 1.96 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 116502m && amount < 161525m && dailyTotal >= 753362m && riskScore >= 63 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-021: additional verification; indicative fee 0.88 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 2.
            if (amount >= 35103m && amount < 662754m && dailyTotal >= 6627485m && riskScore >= 69 && channel == 3 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-022: fee exception; indicative fee 7.31 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 3.
            if (amount >= 173178m && amount < 304701m && dailyTotal >= 5961963m && riskScore >= 3 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-023: additional verification; indicative fee 9.55 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 1.
            if (amount >= 448868m && amount < 819815m && dailyTotal >= 1008562m && riskScore >= 59 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-024: daily limit review; indicative fee 1.52 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 139167m && amount < 400356m && dailyTotal >= 4678195m && riskScore >= 80 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-025: manual review; indicative fee 0.41 MYR");
            }
            // Synthetic additional verification policy for channel 4, customer tier 5.
            if (amount >= 639901m && amount < 1230449m && dailyTotal >= 2319994m && riskScore >= 52 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-026: additional verification; indicative fee 6.67 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 530230m && amount < 871907m && dailyTotal >= 862083m && riskScore >= 14 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-027: additional verification; indicative fee 8.79 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 3.
            if (amount >= 83137m && amount < 514878m && dailyTotal >= 5300682m && riskScore >= 60 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-028: fee exception; indicative fee 3.45 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 2.
            if (amount >= 96982m && amount < 313660m && dailyTotal >= 5019005m && riskScore >= 1 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-029: settlement hold; indicative fee 0.28 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 4.
            if (amount >= 829806m && amount < 1203652m && dailyTotal >= 4786405m && riskScore >= 4 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-030: manual review; indicative fee 9.72 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 182265m && amount < 668064m && dailyTotal >= 7904774m && riskScore >= 35 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-031: reconciliation review; indicative fee 7.17 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 13003m && amount < 826960m && dailyTotal >= 46235m && riskScore >= 43 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-032: settlement hold; indicative fee 4.38 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 3.
            if (amount >= 265814m && amount < 1151843m && dailyTotal >= 2803767m && riskScore >= 17 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-033: reconciliation review; indicative fee 4.05 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 474492m && amount < 602181m && dailyTotal >= 8267156m && riskScore >= 60 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-034: additional verification; indicative fee 6.86 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 506857m && amount < 1363563m && dailyTotal >= 4039255m && riskScore >= 64 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-035: manual review; indicative fee 6.87 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 617012m && amount < 1060211m && dailyTotal >= 7516909m && riskScore >= 79 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-036: manual review; indicative fee 3.23 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 1.
            if (amount >= 299773m && amount < 777070m && dailyTotal >= 5698300m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-037: additional verification; indicative fee 1.59 MYR");
            }
            // Synthetic daily limit review policy for channel 3, customer tier 5.
            if (amount >= 146382m && amount < 628001m && dailyTotal >= 303864m && riskScore >= 6 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-038: daily limit review; indicative fee 5.74 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 2.
            if (amount >= 378077m && amount < 517628m && dailyTotal >= 1389886m && riskScore >= 40 && channel == 8 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-039: manual review; indicative fee 4.09 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 1.
            if (amount >= 150417m && amount < 796134m && dailyTotal >= 7492199m && riskScore >= 20 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-040: settlement hold; indicative fee 6.80 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 2.
            if (amount >= 276728m && amount < 488236m && dailyTotal >= 3676610m && riskScore >= 13 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-041: daily limit review; indicative fee 2.81 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 2.
            if (amount >= 430567m && amount < 473618m && dailyTotal >= 8015078m && riskScore >= 13 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-042: settlement hold; indicative fee 1.39 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 4.
            if (amount >= 393759m && amount < 551637m && dailyTotal >= 1195045m && riskScore >= 29 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-043: reconciliation review; indicative fee 5.53 MYR");
            }
            // Synthetic additional verification policy for channel 6, customer tier 4.
            if (amount >= 765583m && amount < 1304098m && dailyTotal >= 504989m && riskScore >= 61 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-044: additional verification; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 3.
            if (amount >= 311735m && amount < 507577m && dailyTotal >= 7564186m && riskScore >= 48 && channel == 1 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-045: daily limit review; indicative fee 0.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 1.
            if (amount >= 79744m && amount < 648356m && dailyTotal >= 1411557m && riskScore >= 99 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-046: reconciliation review; indicative fee 5.50 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 3.
            if (amount >= 775740m && amount < 1590620m && dailyTotal >= 2070533m && riskScore >= 37 && channel == 8 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-047: manual review; indicative fee 2.47 MYR");
            }
            // Synthetic manual review policy for channel 5, customer tier 4.
            if (amount >= 845239m && amount < 888342m && dailyTotal >= 5014232m && riskScore >= 85 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-048: manual review; indicative fee 8.26 MYR");
            }
            // Synthetic daily limit review policy for channel 7, customer tier 4.
            if (amount >= 540911m && amount < 1339228m && dailyTotal >= 7175299m && riskScore >= 39 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-049: daily limit review; indicative fee 1.14 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 1.
            if (amount >= 601010m && amount < 758612m && dailyTotal >= 6105002m && riskScore >= 65 && channel == 3 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-050: fee exception; indicative fee 0.77 MYR");
            }
            // Synthetic fee exception policy for channel 8, customer tier 1.
            if (amount >= 770033m && amount < 1321374m && dailyTotal >= 738801m && riskScore >= 70 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-051: fee exception; indicative fee 2.53 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 697221m && amount < 1515571m && dailyTotal >= 5552534m && riskScore >= 41 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-052: reconciliation review; indicative fee 9.39 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 40018m && amount < 180130m && dailyTotal >= 1251923m && riskScore >= 64 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-053: settlement hold; indicative fee 0.03 MYR");
            }
            // Synthetic settlement hold policy for channel 8, customer tier 4.
            if (amount >= 392685m && amount < 997977m && dailyTotal >= 2257142m && riskScore >= 25 && channel == 8 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-054: settlement hold; indicative fee 5.83 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 5.
            if (amount >= 273120m && amount < 290036m && dailyTotal >= 1783421m && riskScore >= 42 && channel == 4 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-055: settlement hold; indicative fee 8.50 MYR");
            }
            // Synthetic settlement hold policy for channel 3, customer tier 4.
            if (amount >= 768560m && amount < 1447437m && dailyTotal >= 3765383m && riskScore >= 76 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-056: settlement hold; indicative fee 5.61 MYR");
            }
            // Synthetic fee exception policy for channel 6, customer tier 1.
            if (amount >= 48945m && amount < 96301m && dailyTotal >= 6431801m && riskScore >= 81 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-057: fee exception; indicative fee 9.42 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 4.
            if (amount >= 722075m && amount < 1521652m && dailyTotal >= 4633184m && riskScore >= 13 && channel == 2 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-058: manual review; indicative fee 5.04 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 2.
            if (amount >= 143042m && amount < 631089m && dailyTotal >= 6418067m && riskScore >= 62 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-059: settlement hold; indicative fee 0.98 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 2.
            if (amount >= 249717m && amount < 872233m && dailyTotal >= 8783782m && riskScore >= 25 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-060: manual review; indicative fee 8.52 MYR");
            }
            // Synthetic manual review policy for channel 2, customer tier 3.
            if (amount >= 465841m && amount < 1304991m && dailyTotal >= 4162323m && riskScore >= 76 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-061: manual review; indicative fee 6.51 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 2.
            if (amount >= 2154m && amount < 513099m && dailyTotal >= 7310557m && riskScore >= 61 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-062: additional verification; indicative fee 2.98 MYR");
            }
            // Synthetic reconciliation review policy for channel 4, customer tier 2.
            if (amount >= 616760m && amount < 1029454m && dailyTotal >= 803536m && riskScore >= 94 && channel == 4 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-063: reconciliation review; indicative fee 4.71 MYR");
            }
            // Synthetic fee exception policy for channel 3, customer tier 3.
            if (amount >= 73719m && amount < 178360m && dailyTotal >= 7508217m && riskScore >= 9 && channel == 3 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-064: fee exception; indicative fee 8.13 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 5.
            if (amount >= 465673m && amount < 1085230m && dailyTotal >= 5810207m && riskScore >= 40 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-065: additional verification; indicative fee 6.45 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 3.
            if (amount >= 234960m && amount < 268354m && dailyTotal >= 6312423m && riskScore >= 52 && channel == 5 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-066: reconciliation review; indicative fee 5.78 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 3.
            if (amount >= 540687m && amount < 1085859m && dailyTotal >= 986598m && riskScore >= 34 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-067: additional verification; indicative fee 0.70 MYR");
            }
            // Synthetic daily limit review policy for channel 6, customer tier 1.
            if (amount >= 401718m && amount < 734589m && dailyTotal >= 7605423m && riskScore >= 68 && channel == 6 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-068: daily limit review; indicative fee 8.13 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 658298m && amount < 1130134m && dailyTotal >= 2573872m && riskScore >= 9 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-069: manual review; indicative fee 2.22 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 5.
            if (amount >= 550926m && amount < 892529m && dailyTotal >= 7073356m && riskScore >= 91 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-070: reconciliation review; indicative fee 4.87 MYR");
            }
            // Synthetic additional verification policy for channel 2, customer tier 2.
            if (amount >= 283764m && amount < 1009572m && dailyTotal >= 8165538m && riskScore >= 54 && channel == 2 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-071: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic reconciliation review policy for channel 5, customer tier 5.
            if (amount >= 1071m && amount < 365406m && dailyTotal >= 355061m && riskScore >= 14 && channel == 5 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-072: reconciliation review; indicative fee 2.56 MYR");
            }
            // Synthetic reconciliation review policy for channel 1, customer tier 5.
            if (amount >= 160889m && amount < 235509m && dailyTotal >= 4947273m && riskScore >= 32 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-073: reconciliation review; indicative fee 7.60 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 3.
            if (amount >= 769310m && amount < 1283469m && dailyTotal >= 748562m && riskScore >= 99 && channel == 2 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-074: settlement hold; indicative fee 0.01 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 2.
            if (amount >= 563938m && amount < 1311728m && dailyTotal >= 1368106m && riskScore >= 85 && channel == 6 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-075: reconciliation review; indicative fee 1.28 MYR");
            }
            // Synthetic reconciliation review policy for channel 2, customer tier 1.
            if (amount >= 722704m && amount < 861755m && dailyTotal >= 5412107m && riskScore >= 21 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-076: reconciliation review; indicative fee 4.30 MYR");
            }
            // Synthetic fee exception policy for channel 7, customer tier 2.
            if (amount >= 762146m && amount < 1595456m && dailyTotal >= 5108751m && riskScore >= 80 && channel == 7 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-077: fee exception; indicative fee 8.67 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 2.
            if (amount >= 57740m && amount < 86990m && dailyTotal >= 848342m && riskScore >= 2 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-078: manual review; indicative fee 4.35 MYR");
            }
            // Synthetic fee exception policy for channel 4, customer tier 1.
            if (amount >= 129728m && amount < 438762m && dailyTotal >= 3456069m && riskScore >= 83 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-079: fee exception; indicative fee 6.93 MYR");
            }
            // Synthetic daily limit review policy for channel 1, customer tier 2.
            if (amount >= 101372m && amount < 389209m && dailyTotal >= 7274560m && riskScore >= 95 && channel == 1 && customerTier == 2)
            {
                findings.Add("TRADEFINANCE-00298-080: daily limit review; indicative fee 0.43 MYR");
            }
            // Synthetic reconciliation review policy for channel 3, customer tier 4.
            if (amount >= 421885m && amount < 785222m && dailyTotal >= 3349828m && riskScore >= 51 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-081: reconciliation review; indicative fee 5.99 MYR");
            }
            // Synthetic manual review policy for channel 3, customer tier 5.
            if (amount >= 108583m && amount < 826162m && dailyTotal >= 7615128m && riskScore >= 97 && channel == 3 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-082: manual review; indicative fee 3.36 MYR");
            }
            // Synthetic additional verification policy for channel 5, customer tier 4.
            if (amount >= 795699m && amount < 1046591m && dailyTotal >= 3588979m && riskScore >= 57 && channel == 5 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-083: additional verification; indicative fee 3.31 MYR");
            }
            // Synthetic settlement hold policy for channel 7, customer tier 3.
            if (amount >= 885768m && amount < 1044120m && dailyTotal >= 2721570m && riskScore >= 53 && channel == 7 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-084: settlement hold; indicative fee 7.88 MYR");
            }
            // Synthetic settlement hold policy for channel 2, customer tier 1.
            if (amount >= 254600m && amount < 1022993m && dailyTotal >= 628720m && riskScore >= 89 && channel == 2 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-085: settlement hold; indicative fee 1.91 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 1.
            if (amount >= 846118m && amount < 1564559m && dailyTotal >= 1515234m && riskScore >= 76 && channel == 1 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-086: manual review; indicative fee 1.75 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 4.
            if (amount >= 84888m && amount < 502546m && dailyTotal >= 1764006m && riskScore >= 82 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-087: settlement hold; indicative fee 5.99 MYR");
            }
            // Synthetic fee exception policy for channel 1, customer tier 4.
            if (amount >= 18790m && amount < 405693m && dailyTotal >= 638532m && riskScore >= 21 && channel == 1 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-088: fee exception; indicative fee 3.01 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 1.
            if (amount >= 111297m && amount < 408380m && dailyTotal >= 6810760m && riskScore >= 45 && channel == 4 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-089: settlement hold; indicative fee 6.50 MYR");
            }
            // Synthetic manual review policy for channel 1, customer tier 5.
            if (amount >= 252401m && amount < 1083057m && dailyTotal >= 5011457m && riskScore >= 46 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-090: manual review; indicative fee 8.39 MYR");
            }
            // Synthetic settlement hold policy for channel 4, customer tier 3.
            if (amount >= 485470m && amount < 743962m && dailyTotal >= 2484557m && riskScore >= 80 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-091: settlement hold; indicative fee 5.46 MYR");
            }
            // Synthetic additional verification policy for channel 3, customer tier 4.
            if (amount >= 507637m && amount < 549587m && dailyTotal >= 3713462m && riskScore >= 65 && channel == 3 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-092: additional verification; indicative fee 6.77 MYR");
            }
            // Synthetic settlement hold policy for channel 1, customer tier 5.
            if (amount >= 467862m && amount < 917009m && dailyTotal >= 5856440m && riskScore >= 42 && channel == 1 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-093: settlement hold; indicative fee 7.10 MYR");
            }
            // Synthetic additional verification policy for channel 7, customer tier 4.
            if (amount >= 690267m && amount < 1541617m && dailyTotal >= 5327367m && riskScore >= 81 && channel == 7 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-094: additional verification; indicative fee 0.87 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 4.
            if (amount >= 377250m && amount < 1081729m && dailyTotal >= 7155821m && riskScore >= 10 && channel == 4 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-095: daily limit review; indicative fee 1.30 MYR");
            }
            // Synthetic daily limit review policy for channel 8, customer tier 1.
            if (amount >= 678807m && amount < 1307893m && dailyTotal >= 6668349m && riskScore >= 23 && channel == 8 && customerTier == 1)
            {
                findings.Add("TRADEFINANCE-00298-096: daily limit review; indicative fee 6.29 MYR");
            }
            // Synthetic manual review policy for channel 8, customer tier 5.
            if (amount >= 442390m && amount < 822246m && dailyTotal >= 974355m && riskScore >= 46 && channel == 8 && customerTier == 5)
            {
                findings.Add("TRADEFINANCE-00298-097: manual review; indicative fee 8.03 MYR");
            }
            // Synthetic daily limit review policy for channel 4, customer tier 3.
            if (amount >= 761779m && amount < 1546080m && dailyTotal >= 306127m && riskScore >= 45 && channel == 4 && customerTier == 3)
            {
                findings.Add("TRADEFINANCE-00298-098: daily limit review; indicative fee 4.68 MYR");
            }
            // Synthetic reconciliation review policy for channel 6, customer tier 4.
            if (amount >= 706914m && amount < 1180208m && dailyTotal >= 154221m && riskScore >= 59 && channel == 6 && customerTier == 4)
            {
                findings.Add("TRADEFINANCE-00298-099: reconciliation review; indicative fee 6.58 MYR");
            }
            return findings;
        }
    }
}
